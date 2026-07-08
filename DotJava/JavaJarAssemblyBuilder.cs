using System.Reflection;
using System.Reflection.Emit;
using System.Collections.Concurrent;

namespace DotJava;

public sealed class JavaJarAssemblyBuilder
{
    public JavaJarAssemblyBuildResult BuildAssembly(
        JavaJarArchive jarArchive,
        string assemblyName,
        IJavaRuntimeResolver? fallbackResolver = null)
    {
        ArgumentNullException.ThrowIfNull(jarArchive);
        ArgumentException.ThrowIfNullOrEmpty(assemblyName);

        fallbackResolver ??= new ReflectionJavaRuntimeResolver();

        var assemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(
            new AssemblyName(assemblyName),
            AssemblyBuilderAccess.Run);
        var moduleBuilder = assemblyBuilder.DefineDynamicModule(assemblyName);

        var typeBuilders = new Dictionary<string, TypeBuilder>(StringComparer.Ordinal);
        var pendingCompiledMethods = new List<PendingCompiledMethod>();

        foreach (var (internalName, classFile) in jarArchive.Classes.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            var (namespaceName, typeName) = SplitInternalName(internalName);
            var isInterface = (classFile.AccessFlags & JavaAccessFlags.Interface) != 0;
            var definedType = moduleBuilder.DefineType(
                string.IsNullOrEmpty(namespaceName) ? typeName : $"{namespaceName}.{typeName}",
                BuildTypeAttributes(classFile),
                parent: isInterface ? null : typeof(object));

            typeBuilders[internalName] = definedType;
        }

        foreach (var (internalName, classFile) in jarArchive.Classes.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            var typeBuilder = typeBuilders[internalName];
            ConfigureTypeShape(typeBuilder, classFile, typeBuilders, fallbackResolver);
            DefineFields(typeBuilder, classFile, typeBuilders, fallbackResolver);
        }

        foreach (var (internalName, classFile) in jarArchive.Classes.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            var typeBuilder = typeBuilders[internalName];
            DefineMethodStubs(typeBuilder, classFile, typeBuilders, fallbackResolver, pendingCompiledMethods);
        }

        var createdTypes = new Dictionary<string, Type>(StringComparer.Ordinal);
        foreach (var internalName in GetTypeCreationOrder(jarArchive.Classes))
        {
            var typeBuilder = typeBuilders[internalName];
            try
            {
                var createdType = typeBuilder.CreateType()!;
                createdTypes[internalName] = createdType;
                JavaCompiledMethodDispatcher.RegisterOwnerType(internalName, createdType);
            }
            catch (Exception ex)
            {
                throw new TypeLoadException($"Failed to materialize generated CLR type for Java class '{internalName}'.", ex);
            }
        }

        var translator = new JavaTranslator();
        var generatedResolver = CreateGeneratedTypeResolver(createdTypes, fallbackResolver);
        var compiledMethods = new List<string>();
        var failedMethods = new Dictionary<string, Exception>(StringComparer.Ordinal);

        foreach (var pendingMethod in pendingCompiledMethods)
        {
            try
            {
                var dynamicMethod = translator.TranslateMethod(pendingMethod.ClassFile, pendingMethod.Method, generatedResolver);
                JavaCompiledMethodDispatcher.Register(pendingMethod.MethodKey, dynamicMethod, pendingMethod.IsStatic);
                compiledMethods.Add(pendingMethod.MethodKey);
            }
            catch (Exception ex)
            {
                failedMethods[pendingMethod.MethodKey] = ex;
            }
        }

        return new JavaJarAssemblyBuildResult(
            assemblyBuilder,
            createdTypes,
            jarArchive.Resources,
            compiledMethods,
            failedMethods);
    }

    private static IReadOnlyList<string> GetTypeCreationOrder(IReadOnlyDictionary<string, JavaClassFile> classes)
    {
        var ordered = new List<string>(classes.Count);
        var visited = new HashSet<string>(StringComparer.Ordinal);
        var visiting = new HashSet<string>(StringComparer.Ordinal);

        foreach (var internalName in classes.Keys.OrderBy(name => name, StringComparer.Ordinal))
        {
            VisitType(internalName, classes, visited, visiting, ordered);
        }

        return ordered;
    }

    private static void VisitType(
        string internalName,
        IReadOnlyDictionary<string, JavaClassFile> classes,
        ISet<string> visited,
        ISet<string> visiting,
        ICollection<string> ordered)
    {
        if (visited.Contains(internalName))
        {
            return;
        }

        if (!visiting.Add(internalName))
        {
            return;
        }

        if (classes.TryGetValue(internalName, out var classFile))
        {
            if (!string.IsNullOrEmpty(classFile.SuperClassName) && classes.ContainsKey(classFile.SuperClassName))
            {
                VisitType(classFile.SuperClassName, classes, visited, visiting, ordered);
            }

            foreach (var interfaceIndex in classFile.InterfaceIndices)
            {
                var interfaceName = classFile.ConstantPool.GetClassName(interfaceIndex);
                if (classes.ContainsKey(interfaceName))
                {
                    VisitType(interfaceName, classes, visited, visiting, ordered);
                }
            }
        }

        visiting.Remove(internalName);
        visited.Add(internalName);
        ordered.Add(internalName);
    }

    private static void ConfigureTypeShape(
        TypeBuilder typeBuilder,
        JavaClassFile classFile,
        IReadOnlyDictionary<string, TypeBuilder> typeBuilders,
        IJavaRuntimeResolver fallbackResolver)
    {
        var isInterface = (classFile.AccessFlags & JavaAccessFlags.Interface) != 0;
        if (!isInterface)
        {
            var baseType = ResolveClassType(
                classFile.SuperClassName,
                typeBuilders,
                fallbackResolver,
                fallbackType: typeof(object));

            if (baseType != typeof(object))
            {
                typeBuilder.SetParent(baseType);
            }
        }

        foreach (var interfaceIndex in classFile.InterfaceIndices)
        {
            var interfaceName = classFile.ConstantPool.GetClassName(interfaceIndex);
            var interfaceType = ResolveClassType(interfaceName, typeBuilders, fallbackResolver, fallbackType: typeof(object));
            if (interfaceType.IsInterface)
            {
                typeBuilder.AddInterfaceImplementation(interfaceType);
            }
        }
    }

    private static void DefineFields(
        TypeBuilder typeBuilder,
        JavaClassFile classFile,
        IReadOnlyDictionary<string, TypeBuilder> typeBuilders,
        IJavaRuntimeResolver fallbackResolver)
    {
        foreach (var field in classFile.Fields)
        {
            var fieldType = ResolveDescriptorType(
                JavaDescriptorParser.ParseFieldDescriptor(field.Descriptor),
                typeBuilders,
                fallbackResolver);

            typeBuilder.DefineField(field.Name, fieldType, BuildFieldAttributes(field));
        }
    }

    private static void DefineMethodStubs(
        TypeBuilder typeBuilder,
        JavaClassFile classFile,
        IReadOnlyDictionary<string, TypeBuilder> typeBuilders,
        IJavaRuntimeResolver fallbackResolver,
        ICollection<PendingCompiledMethod> pendingCompiledMethods)
    {
        var isInterface = (classFile.AccessFlags & JavaAccessFlags.Interface) != 0;

        foreach (var method in classFile.Methods)
        {
            var signature = JavaDescriptorParser.ParseMethodDescriptor(method.Descriptor);
            var parameterTypes = signature.ParameterTypes
                .Select(descriptor => ResolveDescriptorType(descriptor, typeBuilders, fallbackResolver))
                .ToArray();

            if (method.Name == "<init>")
            {
                DefineConstructorStub(typeBuilder, classFile, method, parameterTypes, pendingCompiledMethods);
                continue;
            }

            if (method.Name == "<clinit>")
            {
                DefineTypeInitializerStub(typeBuilder, classFile, method, isInterface, pendingCompiledMethods);
                continue;
            }

            var returnType = ResolveDescriptorType(signature.ReturnType, typeBuilders, fallbackResolver);
            var methodAttributes = BuildMethodAttributes(method, isInterface);
            var methodBuilder = typeBuilder.DefineMethod(
                method.Name,
                methodAttributes,
                CallingConventions.Standard,
                returnType,
                parameterTypes);

            if ((methodAttributes & MethodAttributes.Abstract) == 0)
            {
                if (method.Code is not null
                    && method.Name is not "<init>" and not "<clinit>"
                    && method.Name != "$deserializeLambda$")
                {
                    var methodKey = BuildMethodKey(classFile.ThisClassName, method);
                    EmitDispatcherMethodBody(methodBuilder.GetILGenerator(), parameterTypes, returnType, methodKey, isStatic: (methodAttributes & MethodAttributes.Static) != 0);
                    pendingCompiledMethods.Add(new PendingCompiledMethod(methodKey, classFile, method, (methodAttributes & MethodAttributes.Static) != 0));
                }
                else
                {
                    EmitStubMethodBody(methodBuilder.GetILGenerator(), returnType);
                }
            }
        }
    }

    private static void DefineConstructorStub(
        TypeBuilder typeBuilder,
        JavaClassFile classFile,
        JavaMethodDefinition method,
        Type[] parameterTypes,
        ICollection<PendingCompiledMethod> pendingCompiledMethods)
    {
        var constructorBuilder = typeBuilder.DefineConstructor(
            MethodAttributes.Public | MethodAttributes.HideBySig | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName,
            CallingConventions.Standard,
            parameterTypes);

        var il = constructorBuilder.GetILGenerator();
        if (method.Code is not null)
        {
            var methodKey = BuildMethodKey(classFile.ThisClassName, method);
            EmitDispatcherMethodBody(il, parameterTypes, typeof(void), methodKey, isStatic: false);
            pendingCompiledMethods.Add(new PendingCompiledMethod(methodKey, classFile, method, IsStatic: false));
            return;
        }

        var baseConstructor = (typeBuilder.BaseType ?? typeof(object)).GetConstructor(Type.EmptyTypes);
        if (baseConstructor is not null)
        {
            il.Emit(OpCodes.Ldarg_0);
            il.Emit(OpCodes.Call, baseConstructor);
            il.Emit(OpCodes.Ret);
            return;
        }

        il.Emit(OpCodes.Ldstr, $"No parameterless base constructor was found for generated type '{typeBuilder.FullName}'.");
        il.Emit(OpCodes.Newobj, typeof(NotSupportedException).GetConstructor([typeof(string)])!);
        il.Emit(OpCodes.Throw);
    }

    private static void DefineTypeInitializerStub(
        TypeBuilder typeBuilder,
        JavaClassFile classFile,
        JavaMethodDefinition method,
        bool isInterface,
        ICollection<PendingCompiledMethod> pendingCompiledMethods)
    {
        if (isInterface)
        {
            return;
        }

        var typeInitializer = typeBuilder.DefineTypeInitializer();
        var il = typeInitializer.GetILGenerator();
        if (method.Code is not null)
        {
            var methodKey = BuildMethodKey(classFile.ThisClassName, method);
            EmitDispatcherMethodBody(il, [], typeof(void), methodKey, isStatic: true);
            pendingCompiledMethods.Add(new PendingCompiledMethod(methodKey, classFile, method, IsStatic: true));
            return;
        }

        il.Emit(OpCodes.Ret);
    }

    private static void EmitStubMethodBody(ILGenerator il, Type returnType)
    {
        if (returnType == typeof(void))
        {
            il.Emit(OpCodes.Ret);
            return;
        }

        if (returnType.IsValueType)
        {
            var local = il.DeclareLocal(returnType);
            il.Emit(OpCodes.Ldloca_S, local);
            il.Emit(OpCodes.Initobj, returnType);
            il.Emit(OpCodes.Ldloc, local);
            il.Emit(OpCodes.Ret);
            return;
        }

        il.Emit(OpCodes.Ldnull);
        il.Emit(OpCodes.Ret);
    }

    private static void EmitDispatcherMethodBody(
        ILGenerator il,
        IReadOnlyList<Type> parameterTypes,
        Type returnType,
        string methodKey,
        bool isStatic)
    {
        il.Emit(OpCodes.Ldstr, methodKey);

        if (isStatic)
        {
            il.Emit(OpCodes.Ldnull);
        }
        else
        {
            il.Emit(OpCodes.Ldarg_0);
        }

        il.Emit(OpCodes.Ldc_I4, parameterTypes.Count);
        il.Emit(OpCodes.Newarr, typeof(object));

        for (var i = 0; i < parameterTypes.Count; i++)
        {
            il.Emit(OpCodes.Dup);
            il.Emit(OpCodes.Ldc_I4, i);
            il.Emit(OpCodes.Ldarg, isStatic ? i : i + 1);
            if (parameterTypes[i].IsValueType)
            {
                il.Emit(OpCodes.Box, parameterTypes[i]);
            }

            il.Emit(OpCodes.Stelem_Ref);
        }

        il.Emit(OpCodes.Call, JavaCompiledMethodDispatcher.InvokeMethod);
        EmitReturnCast(il, returnType);
    }

    private static void EmitReturnCast(ILGenerator il, Type returnType)
    {
        if (returnType == typeof(void))
        {
            il.Emit(OpCodes.Pop);
            il.Emit(OpCodes.Ret);
            return;
        }

        if (returnType.IsValueType)
        {
            il.Emit(OpCodes.Unbox_Any, returnType);
            il.Emit(OpCodes.Ret);
            return;
        }

        il.Emit(OpCodes.Castclass, returnType);
        il.Emit(OpCodes.Ret);
    }

    private static Type ResolveDescriptorType(
        JavaTypeDescriptor descriptor,
        IReadOnlyDictionary<string, TypeBuilder> typeBuilders,
        IJavaRuntimeResolver fallbackResolver)
    {
        return descriptor.Kind switch
        {
            JavaTypeKind.Object => ResolveClassType(descriptor.InternalName, typeBuilders, fallbackResolver, typeof(object)),
            JavaTypeKind.Array => ResolveDescriptorType(descriptor.ElementType!, typeBuilders, fallbackResolver).MakeArrayType(),
            _ => fallbackResolver.ResolveDescriptorType(descriptor)
        };
    }

    private static Type ResolveClassType(
        string? internalName,
        IReadOnlyDictionary<string, TypeBuilder> typeBuilders,
        IJavaRuntimeResolver fallbackResolver,
        Type fallbackType)
    {
        if (string.IsNullOrEmpty(internalName))
        {
            return fallbackType;
        }

        if (typeBuilders.TryGetValue(internalName, out var typeBuilder))
        {
            return typeBuilder;
        }

        try
        {
            return fallbackResolver.ResolveDescriptorType(new JavaTypeDescriptor(JavaTypeKind.Object, internalName));
        }
        catch
        {
            return fallbackType;
        }
    }

    private static ReflectionJavaRuntimeResolver CreateGeneratedTypeResolver(
        IReadOnlyDictionary<string, Type> createdTypes,
        IJavaRuntimeResolver fallbackResolver)
    {
        var resolver = new ReflectionJavaRuntimeResolver();

        foreach (var (internalName, type) in createdTypes)
        {
            resolver.RegisterType(internalName, type);
        }

        if (fallbackResolver is ReflectionJavaRuntimeResolver reflectionFallback)
        {
            foreach (var internalName in GetFallbackAliases())
            {
                try
                {
                    var type = reflectionFallback.ResolveDescriptorType(new JavaTypeDescriptor(JavaTypeKind.Object, internalName));
                    resolver.RegisterType(internalName, type);
                }
                catch
                {
                }
            }
        }

        return resolver;
    }

    private static IEnumerable<string> GetFallbackAliases()
    {
        yield return "java/lang/Object";
        yield return "java/lang/String";
        yield return "java/lang/Class";
        yield return "igdrasil/scripting/JavaHost";
        yield return "java/lang/Throwable";
        yield return "java/lang/Exception";
        yield return "java/lang/RuntimeException";
        yield return "java/lang/Boolean";
        yield return "java/lang/Byte";
        yield return "java/lang/Character";
        yield return "java/lang/Short";
        yield return "java/lang/Integer";
        yield return "java/lang/Long";
        yield return "java/lang/Float";
        yield return "java/lang/Double";
        yield return "java/lang/Void";
        yield return "java/io/Serializable";
        yield return "java/lang/invoke/SerializedLambda";
        yield return "java/util/Objects";
        yield return "java/util/function/Function";
        yield return "java/util/function/Supplier";
        yield return "java/util/function/Consumer";
        yield return "java/util/function/Predicate";
        yield return "java/util/function/UnaryOperator";
        yield return "java/util/function/BiFunction";
        yield return "java/util/function/BiConsumer";
        yield return "java/util/function/BiPredicate";
        yield return "java/util/function/BinaryOperator";
    }

    private static TypeAttributes BuildTypeAttributes(JavaClassFile classFile)
    {
        var attributes = TypeAttributes.Class | TypeAttributes.AnsiClass | TypeAttributes.AutoLayout | TypeAttributes.BeforeFieldInit;

        if ((classFile.AccessFlags & JavaAccessFlags.Public) != 0)
        {
            attributes |= TypeAttributes.Public;
        }
        else
        {
            attributes |= TypeAttributes.NotPublic;
        }

        if ((classFile.AccessFlags & JavaAccessFlags.Abstract) != 0)
        {
            attributes |= TypeAttributes.Abstract;
        }

        if ((classFile.AccessFlags & JavaAccessFlags.Interface) != 0)
        {
            attributes |= TypeAttributes.Interface | TypeAttributes.Abstract;
        }

        if ((classFile.AccessFlags & JavaAccessFlags.Final) != 0)
        {
            attributes |= TypeAttributes.Sealed;
        }

        return attributes;
    }

    private static FieldAttributes BuildFieldAttributes(JavaFieldDefinition field)
    {
        var attributes = FieldAttributes.Private;

        if ((field.AccessFlags & JavaAccessFlags.Public) != 0)
        {
            attributes = FieldAttributes.Public;
        }
        else if ((field.AccessFlags & JavaAccessFlags.Protected) != 0)
        {
            attributes = FieldAttributes.Family;
        }
        else if ((field.AccessFlags & JavaAccessFlags.Private) != 0)
        {
            attributes = FieldAttributes.Private;
        }
        else
        {
            attributes = FieldAttributes.Assembly;
        }

        if ((field.AccessFlags & JavaAccessFlags.Static) != 0)
        {
            attributes |= FieldAttributes.Static;
        }

        if ((field.AccessFlags & JavaAccessFlags.Final) != 0)
        {
            attributes |= FieldAttributes.InitOnly;
        }

        return attributes;
    }

    private static MethodAttributes BuildMethodAttributes(JavaMethodDefinition method, bool ownerIsInterface)
    {
        var attributes = MethodAttributes.HideBySig;
        var isStatic = (method.AccessFlags & JavaAccessFlags.Static) != 0;
        var isAbstract = (method.AccessFlags & JavaAccessFlags.Abstract) != 0;
        var hasBody = method.Code is not null;

        if ((method.AccessFlags & JavaAccessFlags.Public) != 0)
        {
            attributes |= MethodAttributes.Public;
        }
        else if ((method.AccessFlags & JavaAccessFlags.Protected) != 0)
        {
            attributes |= MethodAttributes.Family;
        }
        else if ((method.AccessFlags & JavaAccessFlags.Private) != 0)
        {
            attributes |= MethodAttributes.Private;
        }
        else
        {
            attributes |= MethodAttributes.Public;
        }

        if (isStatic)
        {
            attributes |= MethodAttributes.Static;
        }

        if (isAbstract || (ownerIsInterface && !isStatic && !hasBody))
        {
            attributes |= MethodAttributes.Abstract | MethodAttributes.Virtual;
        }
        else if (!isStatic)
        {
            attributes |= MethodAttributes.Virtual;
        }

        if (method.Name is "<init>" or "<clinit>")
        {
            attributes |= MethodAttributes.SpecialName | MethodAttributes.RTSpecialName;
        }

        return attributes;
    }

    private static (string NamespaceName, string TypeName) SplitInternalName(string internalName)
    {
        var normalized = internalName.Replace('/', '.');
        var lastDot = normalized.LastIndexOf('.');
        if (lastDot < 0)
        {
            return (string.Empty, normalized);
        }

        return (normalized[..lastDot], normalized[(lastDot + 1)..]);
    }

    private static string BuildMethodKey(string ownerInternalName, JavaMethodDefinition method) =>
        $"{ownerInternalName}::{method.Name}{method.Descriptor}";

    private sealed record PendingCompiledMethod(
        string MethodKey,
        JavaClassFile ClassFile,
        JavaMethodDefinition Method,
        bool IsStatic);
}

public sealed record JavaJarAssemblyBuildResult(
    Assembly Assembly,
    IReadOnlyDictionary<string, Type> Types,
    IReadOnlyDictionary<string, byte[]> Resources,
    IReadOnlyList<string> CompiledMethods,
    IReadOnlyDictionary<string, Exception> FailedMethods);

public static class JavaCompiledMethodDispatcher
{
    private static readonly ConcurrentDictionary<string, CompiledMethodEntry> Entries = new(StringComparer.Ordinal);
    private static readonly ConcurrentDictionary<string, Type> OwnerTypes = new(StringComparer.Ordinal);

    internal static MethodInfo InvokeMethod { get; } =
        typeof(JavaCompiledMethodDispatcher).GetMethod(nameof(Invoke), BindingFlags.Public | BindingFlags.Static)!;

    public static void RegisterOwnerType(string internalName, Type type)
    {
        ArgumentException.ThrowIfNullOrEmpty(internalName);
        ArgumentNullException.ThrowIfNull(type);

        OwnerTypes[internalName] = type;
    }

    public static void Register(string methodKey, MethodInfo method, bool isStatic)
    {
        ArgumentException.ThrowIfNullOrEmpty(methodKey);
        ArgumentNullException.ThrowIfNull(method);

        Entries[methodKey] = new CompiledMethodEntry(method, isStatic);
    }

    public static object? Invoke(string methodKey, object? target, object?[]? args)
    {
        ArgumentException.ThrowIfNullOrEmpty(methodKey);

        if (!Entries.TryGetValue(methodKey, out var entry))
        {
            return InvokeReflectiveFallback(methodKey, target, args ?? []);
        }

        var invokeArgs = entry.IsStatic
            ? args ?? []
            : PrependTarget(target, args);

        return entry.Method.Invoke(obj: null, invokeArgs);
    }

    private static object? InvokeReflectiveFallback(string methodKey, object? target, object?[] args)
    {
        var separatorIndex = methodKey.IndexOf("::", StringComparison.Ordinal);
        if (separatorIndex < 0)
        {
            throw new NotSupportedException($"No translated Java method is registered for '{methodKey}'.");
        }

        var ownerInternalName = methodKey[..separatorIndex];
        var methodSignature = methodKey[(separatorIndex + 2)..];
        var descriptorStart = methodSignature.IndexOf('(');
        if (descriptorStart < 0)
        {
            throw new NotSupportedException($"No translated Java method is registered for '{methodKey}'.");
        }

        var methodName = methodSignature[..descriptorStart];
        var descriptor = methodSignature[descriptorStart..];
        var signature = JavaDescriptorParser.ParseMethodDescriptor(descriptor);
        var parameterTypes = signature.ParameterTypes.Select(ResolveDescriptorType).ToArray();
        var isStatic = target is null;
        var ownerType = isStatic
            ? ResolveOwnerType(ownerInternalName)
            : target!.GetType();

        var flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy
            | (isStatic ? BindingFlags.Static : BindingFlags.Instance);

        var clrMethodName = ToClrMethodName(methodName);
        var method = ownerType.GetMethod(methodName, flags, binder: null, types: parameterTypes, modifiers: null)
            ?? ownerType.GetMethod(clrMethodName, flags, binder: null, types: parameterTypes, modifiers: null);
        if (method is null)
        {
            if (parameterTypes.Length == 0)
            {
                var property = ownerType.GetProperty(clrMethodName, flags);
                if (property is not null)
                {
                    return property.GetValue(target);
                }
            }

            throw new NotSupportedException($"No translated Java method is registered for '{methodKey}'.");
        }

        return method.Invoke(target, args);
    }

    private static Type ResolveOwnerType(string internalName)
    {
        if (OwnerTypes.TryGetValue(internalName, out var ownerType))
        {
            return ownerType;
        }

        return internalName switch
        {
            "java/lang/Object" => typeof(object),
            "java/lang/String" => typeof(string),
            "java/util/Objects" => typeof(JavaUtilObjects),
            _ => Type.GetType(internalName.Replace('/', '.'))
                 ?? throw new TypeLoadException($"Unable to resolve Java type '{internalName}' to a CLR type.")
        };
    }

    private static Type ResolveDescriptorType(JavaTypeDescriptor descriptor)
    {
        return descriptor.Kind switch
        {
            JavaTypeKind.Byte => typeof(byte),
            JavaTypeKind.Char => typeof(char),
            JavaTypeKind.Double => typeof(double),
            JavaTypeKind.Float => typeof(float),
            JavaTypeKind.Int => typeof(int),
            JavaTypeKind.Long => typeof(long),
            JavaTypeKind.Short => typeof(short),
            JavaTypeKind.Boolean => typeof(bool),
            JavaTypeKind.Void => typeof(void),
            JavaTypeKind.Object => ResolveOwnerType(descriptor.InternalName!),
            JavaTypeKind.Array => ResolveDescriptorType(descriptor.ElementType!).MakeArrayType(),
            _ => typeof(object)
        };
    }

    private static string ToClrMethodName(string javaMethodName)
    {
        if (string.IsNullOrEmpty(javaMethodName))
        {
            return javaMethodName;
        }

        if (char.IsUpper(javaMethodName[0]))
        {
            return javaMethodName;
        }

        return char.ToUpperInvariant(javaMethodName[0]) + javaMethodName[1..];
    }

    private static object?[] PrependTarget(object? target, object?[]? args)
    {
        var result = new object?[1 + (args?.Length ?? 0)];
        result[0] = target;

        if (args is not null)
        {
            Array.Copy(args, 0, result, 1, args.Length);
        }

        return result;
    }

    private sealed record CompiledMethodEntry(MethodInfo Method, bool IsStatic);
}
