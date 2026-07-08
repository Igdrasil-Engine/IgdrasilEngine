using System.Reflection;

namespace DotJava;

public interface IJavaRuntimeResolver
{
    object? ResolveConstant(JavaClassFile classFile, ushort constantPoolIndex);
    Type ResolveClassType(JavaClassFile classFile, ushort classConstantIndex);
    FieldInfo ResolveField(JavaClassFile classFile, ushort fieldRefIndex);
    MethodBase ResolveMethod(JavaClassFile classFile, ushort methodRefIndex, JavaOpCode opcode);
    MethodInfo ResolveInvokeDynamicMethod(JavaClassFile classFile, ushort invokeDynamicIndex);
    Type ResolvePrimitiveArrayType(byte atype);
    Type ResolveDescriptorType(JavaTypeDescriptor descriptor);
}

public sealed class ReflectionJavaRuntimeResolver : IJavaRuntimeResolver
{
    private readonly Dictionary<string, Type> _typeMap = new()
    {
        ["java/lang/Object"] = typeof(object),
        ["java/lang/String"] = typeof(string),
        ["java/lang/Class"] = typeof(Type),
        ["java/lang/Throwable"] = typeof(Exception),
        ["java/lang/Exception"] = typeof(Exception),
        ["java/lang/RuntimeException"] = typeof(Exception),
        ["java/lang/Boolean"] = typeof(bool),
        ["java/lang/Byte"] = typeof(byte),
        ["java/lang/Character"] = typeof(char),
        ["java/lang/Short"] = typeof(short),
        ["java/lang/Integer"] = typeof(int),
        ["java/lang/Long"] = typeof(long),
        ["java/lang/Float"] = typeof(float),
        ["java/lang/Double"] = typeof(double),
        ["java/lang/Void"] = typeof(void),
        ["java/io/Serializable"] = typeof(object),
        ["java/lang/invoke/SerializedLambda"] = typeof(object),
        ["java/util/Objects"] = typeof(JavaUtilObjects),
        ["java/util/function/Function"] = typeof(IJavaFunction),
        ["java/util/function/Supplier"] = typeof(IJavaSupplier),
        ["java/util/function/Consumer"] = typeof(IJavaConsumer),
        ["java/util/function/Predicate"] = typeof(IJavaPredicate),
        ["java/util/function/UnaryOperator"] = typeof(IJavaUnaryOperator),
        ["java/util/function/BiFunction"] = typeof(IJavaBiFunction),
        ["java/util/function/BiConsumer"] = typeof(IJavaBiConsumer),
        ["java/util/function/BiPredicate"] = typeof(IJavaBiPredicate),
        ["java/util/function/BinaryOperator"] = typeof(IJavaBinaryOperator),
    };

    private readonly Dictionary<(string Owner, string Name, string Descriptor), MethodInfo> _invokeDynamicMap = new();

    public void RegisterType(string internalName, Type type) => _typeMap[internalName] = type;

    public void RegisterInvokeDynamicTarget(string ownerInternalName, string name, string descriptor, MethodInfo methodInfo) =>
        _invokeDynamicMap[(ownerInternalName, name, descriptor)] = methodInfo;

    public object? ResolveConstant(JavaClassFile classFile, ushort constantPoolIndex)
    {
        var entry = classFile.ConstantPool.GetEntry(constantPoolIndex);
        var raw = classFile.ConstantPool.ResolveRawConstant(constantPoolIndex);
        return entry is JavaClassInfo && raw is string internalName
            ? ResolveInternalName(internalName)
            : raw;
    }

    public Type ResolveClassType(JavaClassFile classFile, ushort classConstantIndex) =>
        ResolveInternalName(classFile.ConstantPool.GetClassName(classConstantIndex));

    public FieldInfo ResolveField(JavaClassFile classFile, ushort fieldRefIndex)
    {
        var member = classFile.ConstantPool.GetMemberReference(fieldRefIndex);
        var ownerType = ResolveInternalName(member.OwnerInternalName);
        var fieldType = ResolveDescriptorType(JavaDescriptorParser.ParseFieldDescriptor(member.NameAndType.Descriptor));

        var field = ownerType.GetField(
            member.NameAndType.Name,
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.FlattenHierarchy);

        if (field is null)
        {
            throw new MissingFieldException(ownerType.FullName, member.NameAndType.Name);
        }

        if (field.FieldType != fieldType)
        {
            throw new MissingFieldException(ownerType.FullName, $"{member.NameAndType.Name}:{fieldType.FullName}");
        }

        return field;
    }

    public MethodBase ResolveMethod(JavaClassFile classFile, ushort methodRefIndex, JavaOpCode opcode)
    {
        var member = classFile.ConstantPool.GetMemberReference(methodRefIndex);
        var ownerType = ResolveInternalName(member.OwnerInternalName);
        var signature = JavaDescriptorParser.ParseMethodDescriptor(member.NameAndType.Descriptor);
        var parameterTypes = signature.ParameterTypes.Select(ResolveDescriptorType).ToArray();

        if (member.NameAndType.Name == "<init>")
        {
            var ctor = ownerType.GetConstructor(
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                binder: null,
                types: parameterTypes,
                modifiers: null);

            return ctor ?? throw new MissingMethodException(ownerType.FullName, ".ctor");
        }

        var flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy
            | (opcode == JavaOpCode.InvokeStatic ? BindingFlags.Static : BindingFlags.Instance);

        var method = ownerType.GetMethod(
            member.NameAndType.Name,
            flags,
            binder: null,
            types: parameterTypes,
            modifiers: null);

        method ??= ownerType.GetMethod(
            ToClrMemberName(member.NameAndType.Name),
            flags,
            binder: null,
            types: parameterTypes,
            modifiers: null);

        if (method is not null)
        {
            return method;
        }

        if (parameterTypes.Length == 0)
        {
            var property = ownerType.GetProperty(
                ToClrMemberName(member.NameAndType.Name),
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.FlattenHierarchy);

            if (property is not null && property.PropertyType == ResolveDescriptorType(signature.ReturnType))
            {
                var accessor = property.GetMethod;
                if (accessor is not null)
                {
                    return accessor;
                }
            }
        }

        throw new MissingMethodException(ownerType.FullName, member.NameAndType.Name);
    }

    public MethodInfo ResolveInvokeDynamicMethod(JavaClassFile classFile, ushort invokeDynamicIndex)
    {
        var invokeDynamicInfo = classFile.ConstantPool.Get<JavaInvokeDynamicInfo>(invokeDynamicIndex);
        var nameAndType = classFile.ConstantPool.GetNameAndType(invokeDynamicInfo.NameAndTypeIndex);

        if (invokeDynamicInfo.BootstrapMethodAttributeIndex < classFile.BootstrapMethods.Count)
        {
            var bootstrap = classFile.BootstrapMethods[invokeDynamicInfo.BootstrapMethodAttributeIndex];
            var handle = classFile.ConstantPool.Get<JavaMethodHandleInfo>(bootstrap.BootstrapMethodRef);
            var bootstrapMember = classFile.ConstantPool.GetMemberReference(handle.ReferenceIndex);

            if (_invokeDynamicMap.TryGetValue(
                    (bootstrapMember.OwnerInternalName, nameAndType.Name, nameAndType.Descriptor),
                    out var method))
            {
                return method;
            }
        }

        throw new NotSupportedException(
            $"No invokedynamic target registered for call site '{nameAndType.Name}{nameAndType.Descriptor}'.");
    }

    public Type ResolvePrimitiveArrayType(byte atype) =>
        atype switch
        {
            4 => typeof(bool),
            5 => typeof(char),
            6 => typeof(float),
            7 => typeof(double),
            8 => typeof(byte),
            9 => typeof(short),
            10 => typeof(int),
            11 => typeof(long),
            _ => throw new NotSupportedException($"Unsupported JVM primitive array type code: {atype}")
        };

    public Type ResolveDescriptorType(JavaTypeDescriptor descriptor)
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
            JavaTypeKind.Object => ResolveInternalName(descriptor.InternalName!),
            JavaTypeKind.Array => ResolveDescriptorType(descriptor.ElementType!).MakeArrayType(),
            _ => throw new NotSupportedException($"Unsupported descriptor kind: {descriptor.Kind}")
        };
    }

    private Type ResolveInternalName(string internalName)
    {
        if (internalName.StartsWith("[", StringComparison.Ordinal))
        {
            return ResolveDescriptorType(JavaDescriptorParser.ParseFieldDescriptor(internalName));
        }

        if (_typeMap.TryGetValue(internalName, out var mapped))
        {
            return mapped;
        }

        var clrName = internalName.Replace('/', '.');
        return Type.GetType(clrName)
               ?? throw new TypeLoadException($"Unable to resolve Java type '{internalName}' to a CLR type.");
    }

    private static string ToClrMemberName(string javaMemberName)
    {
        if (string.IsNullOrEmpty(javaMemberName) || char.IsUpper(javaMemberName[0]))
        {
            return javaMemberName;
        }

        return char.ToUpperInvariant(javaMemberName[0]) + javaMemberName[1..];
    }
}

public static class JavaDescriptorParser
{
    public static JavaMethodDescriptor ParseMethodDescriptor(string descriptor)
    {
        var position = 0;
        if (descriptor[position++] != '(')
        {
            throw new FormatException($"Invalid method descriptor: {descriptor}");
        }

        var parameters = new List<JavaTypeDescriptor>();
        while (descriptor[position] != ')')
        {
            parameters.Add(ParseType(descriptor, ref position));
        }

        position++;
        var returnType = ParseType(descriptor, ref position);
        return new JavaMethodDescriptor(parameters, returnType);
    }

    public static JavaTypeDescriptor ParseFieldDescriptor(string descriptor)
    {
        var position = 0;
        return ParseType(descriptor, ref position);
    }

    private static JavaTypeDescriptor ParseType(string descriptor, ref int position)
    {
        return descriptor[position++] switch
        {
            'B' => new JavaTypeDescriptor(JavaTypeKind.Byte),
            'C' => new JavaTypeDescriptor(JavaTypeKind.Char),
            'D' => new JavaTypeDescriptor(JavaTypeKind.Double),
            'F' => new JavaTypeDescriptor(JavaTypeKind.Float),
            'I' => new JavaTypeDescriptor(JavaTypeKind.Int),
            'J' => new JavaTypeDescriptor(JavaTypeKind.Long),
            'S' => new JavaTypeDescriptor(JavaTypeKind.Short),
            'Z' => new JavaTypeDescriptor(JavaTypeKind.Boolean),
            'V' => new JavaTypeDescriptor(JavaTypeKind.Void),
            'L' => ParseObjectType(descriptor, ref position),
            '[' => new JavaTypeDescriptor(JavaTypeKind.Array, ElementType: ParseType(descriptor, ref position)),
            var token => throw new FormatException($"Unsupported descriptor token '{token}' in '{descriptor}'.")
        };
    }

    private static JavaTypeDescriptor ParseObjectType(string descriptor, ref int position)
    {
        var semicolon = descriptor.IndexOf(';', position);
        if (semicolon < 0)
        {
            throw new FormatException($"Invalid object descriptor: {descriptor}");
        }

        var internalName = descriptor[position..semicolon];
        position = semicolon + 1;
        return new JavaTypeDescriptor(JavaTypeKind.Object, InternalName: internalName);
    }
}

public sealed record JavaMethodDescriptor(
    IReadOnlyList<JavaTypeDescriptor> ParameterTypes,
    JavaTypeDescriptor ReturnType);

public sealed record JavaTypeDescriptor(
    JavaTypeKind Kind,
    string? InternalName = null,
    JavaTypeDescriptor? ElementType = null);

public enum JavaTypeKind
{
    Byte,
    Char,
    Double,
    Float,
    Int,
    Long,
    Short,
    Boolean,
    Void,
    Object,
    Array,
}
