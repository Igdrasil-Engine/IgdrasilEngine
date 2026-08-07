using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text;
using DotJava;
using IgdrasilEngine.Engine.Scripting.Contexts;

namespace IgdrasilEngine.Engine.Scripting.Java;

public class JavaEngine : IScriptEngine<object, Stream, JavaModuleInterface>
{
    private const string MainManifestPath = "META-INF/MANIFEST.MF";
    private readonly Dictionary<string, object?> _values = new(StringComparer.Ordinal);
    private readonly Dictionary<string, IScriptContext> _contexts = new(StringComparer.Ordinal);
    private readonly List<Module<JavaModuleInterface>> _modules = [];
    private readonly DefaultTypeValidator _typeValidator = new();

    public JavaEngine(string name)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        Name = name;
    }

    public string Name { get; }

    public string LanguageName => "Java";

    public IScript<object> Compile(Stream script)
    {
        ArgumentNullException.ThrowIfNull(script);
        return new JavaArtifactExecutable(this, ReadAllBytes(script));
    }

    public IScript<object> Compile(string script) => new JavaExecutable(this, script);

    public IScript<object> CompileJavaSource(
        string sourceCode,
        string fileName,
        string? compilerPath = null) =>
        CompileSource(sourceCode, fileName, JavaSourceLanguage.Java, compilerPath);

    public IScript<object> CompileKotlinSource(
        string sourceCode,
        string fileName,
        string? compilerPath = null) =>
        CompileSource(sourceCode, fileName, JavaSourceLanguage.Kotlin, compilerPath);

    public IScript<object> CompileJavaFile(
        string sourcePath,
        string? compilerPath = null) =>
        CompileFile(sourcePath, JavaSourceLanguage.Java, compilerPath);

    public IScript<object> CompileKotlinFile(
        string sourcePath,
        string? compilerPath = null) =>
        CompileFile(sourcePath, JavaSourceLanguage.Kotlin, compilerPath);

    public object Evaluate(Stream script)
    {
        ArgumentNullException.ThrowIfNull(script);
        var artifact = JavaArtifact.Read(script);
        return EvaluateArtifact(artifact);
    }

    public object Evaluate(string script)
    {
        ArgumentException.ThrowIfNullOrEmpty(script);

        var trimmed = script.Trim();
        if (TryResolveRegisteredMember(trimmed, out var value))
        {
            return value!;
        }

        throw new NotSupportedException(
            "Direct Java source evaluation is not implemented yet. Pass a compiled .class/.jar stream or use registered module members.");
    }

    public object EvaluateJavaSource(
        string sourceCode,
        string fileName,
        string? compilerPath = null) =>
        EvaluateSource(sourceCode, fileName, JavaSourceLanguage.Java, compilerPath);

    public object EvaluateKotlinSource(
        string sourceCode,
        string fileName,
        string? compilerPath = null) =>
        EvaluateSource(sourceCode, fileName, JavaSourceLanguage.Kotlin, compilerPath);

    public object EvaluateJavaFile(
        string sourcePath,
        string? compilerPath = null) =>
        EvaluateFile(sourcePath, JavaSourceLanguage.Java, compilerPath);

    public object EvaluateKotlinFile(
        string sourcePath,
        string? compilerPath = null) =>
        EvaluateFile(sourcePath, JavaSourceLanguage.Kotlin, compilerPath);

    public void Execute(Stream script)
    {
        _ = Evaluate(script);
    }

    public void Execute(string script)
    {
        _ = Evaluate(script);
    }

    public void ExecuteJavaSource(
        string sourceCode,
        string fileName,
        string? compilerPath = null) =>
        _ = EvaluateJavaSource(sourceCode, fileName, compilerPath);

    public void ExecuteKotlinSource(
        string sourceCode,
        string fileName,
        string? compilerPath = null) =>
        _ = EvaluateKotlinSource(sourceCode, fileName, compilerPath);

    public void ExecuteJavaFile(
        string sourcePath,
        string? compilerPath = null) =>
        _ = EvaluateJavaFile(sourcePath, compilerPath);

    public void ExecuteKotlinFile(
        string sourcePath,
        string? compilerPath = null) =>
        _ = EvaluateKotlinFile(sourcePath, compilerPath);

    public void RegisterModule(Module<JavaModuleInterface> module)
    {
        ArgumentNullException.ThrowIfNull(module);

        var compatibility = module.CheckCompatibility();
        if (!compatibility.IsCompatible)
        {
            throw new InvalidOperationException(
                $"Module '{module.Name}' is not compatible with JavaEngine: {compatibility.Reason}");
        }

        var moduleInterface = new JavaModuleInterface(type => type, _typeValidator);
        module.Initialize(moduleInterface);

        foreach (var (path, value) in moduleInterface.Entries)
        {
            _values[CombineModulePath(module.Name, path)] = value;
        }

        _modules.Add(module);
        _modules.Sort((left, right) => left.InitializationOrder.CompareTo(right.InitializationOrder));
        module.OnInitialized();
    }

    public JavaJarAssemblyBuildResult LoadJarModule(
        string moduleName,
        string jarPath,
        string? rootPath = null,
        IJavaRuntimeResolver? runtimeResolver = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(moduleName);
        ArgumentException.ThrowIfNullOrEmpty(jarPath);

        using var stream = File.OpenRead(jarPath);
        return LoadModule(moduleName, stream, rootPath, runtimeResolver);
    }

    public JavaJarAssemblyBuildResult LoadModule(
        string moduleName,
        Stream artifactStream,
        string? rootPath = null,
        IJavaRuntimeResolver? runtimeResolver = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(moduleName);
        ArgumentNullException.ThrowIfNull(artifactStream);

        var artifact = JavaArtifact.Read(artifactStream);
        var archive = CreateArchive(artifact);
        var buildResult = BuildAssembly(archive, moduleName, runtimeResolver);
        RegisterModule(new JavaJarModule(moduleName, buildResult, archive, rootPath));
        return buildResult;
    }

    public JavaJarAssemblyBuildResult LoadJarModule(
        string moduleName,
        JavaJarArchive jarArchive,
        string? rootPath = null,
        IJavaRuntimeResolver? runtimeResolver = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(moduleName);
        ArgumentNullException.ThrowIfNull(jarArchive);

        var buildResult = BuildAssembly(jarArchive, moduleName, runtimeResolver);
        RegisterModule(new JavaJarModule(moduleName, buildResult, jarArchive, rootPath));
        return buildResult;
    }

    public void SetValue<T>(string key, T value)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);
        _values[key] = value;
    }

    public void DeleteValue<T>(string key)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);
        _values.Remove(key);
    }

    public T? GetValue<T>(string name)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        return _values.TryGetValue(name, out var value) && value is T typedValue ? typedValue : default;
    }

    public bool TryGetValue<T>(string name, [NotNullWhen(true)] out T? value)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);

        if (_values.TryGetValue(name, out var rawValue) && rawValue is T typedValue)
        {
            value = typedValue;
            return true;
        }

        value = default;
        return false;
    }

    public Task<IScript<object>> CompileAsync(string script, CancellationToken cancellationToken = default) =>
        Task.FromResult(Compile(script));

    public Task<IScript<object>> CompileAsync(Stream script, CancellationToken cancellationToken = default) =>
        Task.FromResult(Compile(script));

    public Task<IScript<object>> CompileJavaSourceAsync(
        string sourceCode,
        string fileName,
        string? compilerPath = null,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => CompileJavaSource(sourceCode, fileName, compilerPath), cancellationToken);

    public Task<IScript<object>> CompileKotlinSourceAsync(
        string sourceCode,
        string fileName,
        string? compilerPath = null,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => CompileKotlinSource(sourceCode, fileName, compilerPath), cancellationToken);

    public Task<IScript<object>> CompileJavaFileAsync(
        string sourcePath,
        string? compilerPath = null,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => CompileJavaFile(sourcePath, compilerPath), cancellationToken);

    public Task<IScript<object>> CompileKotlinFileAsync(
        string sourcePath,
        string? compilerPath = null,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => CompileKotlinFile(sourcePath, compilerPath), cancellationToken);

    public Task<object> EvaluateAsync(string script, CancellationToken cancellationToken = default) =>
        Task.FromResult(Evaluate(script));

    public Task<object> EvaluateAsync(Stream script, CancellationToken cancellationToken = default) =>
        Task.FromResult(Evaluate(script));

    public Task<object> EvaluateJavaSourceAsync(
        string sourceCode,
        string fileName,
        string? compilerPath = null,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => EvaluateJavaSource(sourceCode, fileName, compilerPath), cancellationToken);

    public Task<object> EvaluateKotlinSourceAsync(
        string sourceCode,
        string fileName,
        string? compilerPath = null,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => EvaluateKotlinSource(sourceCode, fileName, compilerPath), cancellationToken);

    public Task<object> EvaluateJavaFileAsync(
        string sourcePath,
        string? compilerPath = null,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => EvaluateJavaFile(sourcePath, compilerPath), cancellationToken);

    public Task<object> EvaluateKotlinFileAsync(
        string sourcePath,
        string? compilerPath = null,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => EvaluateKotlinFile(sourcePath, compilerPath), cancellationToken);

    public Task ExecuteAsync(string script, CancellationToken cancellationToken = default)
    {
        Execute(script);
        return Task.CompletedTask;
    }

    public Task ExecuteAsync(Stream script, CancellationToken cancellationToken = default)
    {
        Execute(script);
        return Task.CompletedTask;
    }

    public Task ExecuteJavaSourceAsync(
        string sourceCode,
        string fileName,
        string? compilerPath = null,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => ExecuteJavaSource(sourceCode, fileName, compilerPath), cancellationToken);

    public Task ExecuteKotlinSourceAsync(
        string sourceCode,
        string fileName,
        string? compilerPath = null,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => ExecuteKotlinSource(sourceCode, fileName, compilerPath), cancellationToken);

    public Task ExecuteJavaFileAsync(
        string sourcePath,
        string? compilerPath = null,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => ExecuteJavaFile(sourcePath, compilerPath), cancellationToken);

    public Task ExecuteKotlinFileAsync(
        string sourcePath,
        string? compilerPath = null,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => ExecuteKotlinFile(sourcePath, compilerPath), cancellationToken);

    public bool TryEvaluate(string script, [NotNullWhen(true)] out object? result)
    {
        try
        {
            result = Evaluate(script);
            return true;
        }
        catch
        {
            result = null;
            return false;
        }
    }

    public bool TryEvaluate(Stream script, [NotNullWhen(true)] out object? result)
    {
        try
        {
            result = Evaluate(script);
            return true;
        }
        catch
        {
            result = null;
            return false;
        }
    }

    public async Task<(bool Success, object? Result)> TryEvaluateAsync(string script, CancellationToken cancellationToken = default)
    {
        try
        {
            return (true, await EvaluateAsync(script, cancellationToken));
        }
        catch
        {
            return (false, null);
        }
    }

    public async Task<(bool Success, object? Result)> TryEvaluateAsync(Stream script, CancellationToken cancellationToken = default)
    {
        try
        {
            return (true, await EvaluateAsync(script, cancellationToken));
        }
        catch
        {
            return (false, null);
        }
    }

    public IScriptEngineProfiler? Profiler => null;

    public IScriptCache<object>? Cache => null;

    public IScriptDebugger? Debugger => null;

    public void Update(float deltaTime)
    {
        foreach (var module in _modules)
        {
            module.Update(deltaTime);
        }
    }

    public IScriptContext CreateContext()
    {
        var context = new DefaultScriptContext();
        _contexts[context.ContextId] = context;
        return context;
    }

    public bool RemoveContext(string contextId)
    {
        ArgumentException.ThrowIfNullOrEmpty(contextId);

        if (!_contexts.Remove(contextId, out var context))
        {
            return false;
        }

        context.Dispose();
        return true;
    }

    public IScriptContext? GetContext(string contextId)
    {
        ArgumentException.ThrowIfNullOrEmpty(contextId);
        return _contexts.GetValueOrDefault(contextId);
    }

    public void Dispose()
    {
        foreach (var module in _modules)
        {
            module.Shutdown();
        }

        foreach (var context in _contexts.Values)
        {
            context.Dispose();
        }

        _modules.Clear();
        _contexts.Clear();
        _values.Clear();
        GC.SuppressFinalize(this);
    }

    internal IReadOnlyDictionary<string, object?> GetRegisteredEntries() => _values;

    internal object? GetRegisteredMember(string path)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);
        return _values.GetValueOrDefault(path);
    }

    internal bool HasRegisteredMember(string path)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);
        return _values.ContainsKey(path);
    }

    internal object? InvokeRegisteredMember(string path, object?[]? args = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);

        if (!_values.TryGetValue(path, out var member))
        {
            throw new KeyNotFoundException($"Registered Java module member '{path}' was not found.");
        }

        return member switch
        {
            Delegate del => del.DynamicInvoke(args),
            _ when args is null || args.Length == 0 => member,
            _ => throw new InvalidOperationException($"Registered member '{path}' is not callable.")
        };
    }

    private IScript<object> CompileSource(
        string sourceCode,
        string fileName,
        JavaSourceLanguage language,
        string? compilerPath)
    {
        var compilationResult = CompileSourceArtifact(sourceCode, fileName, language, compilerPath);
        return new JavaArtifactExecutable(this, compilationResult.ArtifactBytes);
    }

    private object EvaluateSource(
        string sourceCode,
        string fileName,
        JavaSourceLanguage language,
        string? compilerPath)
    {
        var compilationResult = CompileSourceArtifact(sourceCode, fileName, language, compilerPath);
        using var artifactStream = compilationResult.OpenReadStream();
        return Evaluate(artifactStream);
    }

    private IScript<object> CompileFile(
        string sourcePath,
        JavaSourceLanguage language,
        string? compilerPath)
    {
        var compilationResult = CompileFileArtifact(sourcePath, language, compilerPath);
        return new JavaArtifactExecutable(this, compilationResult.ArtifactBytes);
    }

    private object EvaluateFile(
        string sourcePath,
        JavaSourceLanguage language,
        string? compilerPath)
    {
        var compilationResult = CompileFileArtifact(sourcePath, language, compilerPath);
        using var artifactStream = compilationResult.OpenReadStream();
        return Evaluate(artifactStream);
    }

    private static JavaCompilationResult CompileSourceArtifact(
        string sourceCode,
        string fileName,
        JavaSourceLanguage language,
        string? compilerPath) =>
        language switch
        {
            JavaSourceLanguage.Java => JavaCompilation.CompileJavaSource(
                sourceCode,
                fileName,
                JavaCompilationTarget.Jar,
                outputPath: null,
                compilerPath: compilerPath),
            JavaSourceLanguage.Kotlin => JavaCompilation.CompileKotlinSource(
                sourceCode,
                fileName,
                JavaCompilationTarget.Jar,
                outputPath: null,
                compilerPath: compilerPath),
            _ => throw new NotSupportedException($"Unsupported source language '{language}'.")
        };

    private static JavaCompilationResult CompileFileArtifact(
        string sourcePath,
        JavaSourceLanguage language,
        string? compilerPath) =>
        language switch
        {
            JavaSourceLanguage.Java => JavaCompilation.CompileJavaFile(
                sourcePath,
                JavaCompilationTarget.Jar,
                outputPath: null,
                compilerPath: compilerPath),
            JavaSourceLanguage.Kotlin => JavaCompilation.CompileKotlinFile(
                sourcePath,
                JavaCompilationTarget.Jar,
                outputPath: null,
                compilerPath: compilerPath),
            _ => throw new NotSupportedException($"Unsupported source language '{language}'.")
        };

    private object EvaluateArtifact(JavaArtifact artifact)
    {
        var archive = CreateArchive(artifact);
        var buildResult = BuildAssembly(archive, "Artifact", runtimeResolver: null);

        using var scope = JavaHostRuntime.Push(this);
        if (TryInvokeEntryPoint(buildResult, archive, out var result))
        {
            return result!;
        }

        return buildResult;
    }

    private JavaJarAssemblyBuildResult BuildAssembly(
        JavaJarArchive archive,
        string moduleName,
        IJavaRuntimeResolver? runtimeResolver)
    {
        var builder = new JavaJarAssemblyBuilder();
        return builder.BuildAssembly(
            archive,
            $"{Name}.{moduleName}.{Guid.NewGuid():N}",
            runtimeResolver ?? CreateRuntimeResolver());
    }

    private ReflectionJavaRuntimeResolver CreateRuntimeResolver()
    {
        var resolver = new ReflectionJavaRuntimeResolver();
        resolver.RegisterType("igdrasil/scripting/JavaHost", typeof(JavaHostRuntime));
        return resolver;
    }

    private bool TryResolveRegisteredMember(string script, out object? value)
    {
        if (_values.TryGetValue(script, out value))
        {
            return true;
        }

        if (script.EndsWith("()", StringComparison.Ordinal))
        {
            var memberName = script[..^2];
            if (_values.TryGetValue(memberName, out var callable) && callable is Delegate method && method.Method.GetParameters().Length == 0)
            {
                value = method.DynamicInvoke();
                return true;
            }
        }

        value = null;
        return false;
    }

    private static JavaJarArchive CreateArchive(JavaArtifact artifact)
    {
        return artifact.Kind switch
        {
            JavaArtifactKind.Jar => JavaJarArchive.Open(new MemoryStream(artifact.Bytes, writable: false), artifact.SourceName),
            JavaArtifactKind.Class => CreateSingleClassArchive(artifact),
            _ => throw new NotSupportedException($"Unsupported Java artifact kind '{artifact.Kind}'.")
        };
    }

    private static JavaJarArchive CreateSingleClassArchive(JavaArtifact artifact)
    {
        var classFile = JavaClassFile.Parse(artifact.Bytes);
        var classes = new Dictionary<string, JavaClassFile>(StringComparer.Ordinal)
        {
            [classFile.ThisClassName] = classFile
        };

        return JavaJarArchive.Create(classes, sourcePath: artifact.SourceName);
    }

    private static bool TryInvokeEntryPoint(
        JavaJarAssemblyBuildResult buildResult,
        JavaJarArchive archive,
        out object? result)
    {
        if (TryResolveManifestEntryPoint(buildResult, archive, out result))
        {
            return true;
        }

        foreach (var type in buildResult.Types.Values.OrderBy(type => type.FullName, StringComparer.Ordinal))
        {
            if (TryInvokeEntryPoint(buildResult, type, out result))
            {
                return true;
            }
        }

        result = null;
        return false;
    }

    private static bool TryResolveManifestEntryPoint(
        JavaJarAssemblyBuildResult buildResult,
        JavaJarArchive archive,
        out object? result)
    {
        result = null;
        if (!archive.Resources.TryGetValue(MainManifestPath, out var manifestBytes))
        {
            return false;
        }

        var mainClassName = TryGetManifestValue(manifestBytes, "Main-Class");
        if (string.IsNullOrWhiteSpace(mainClassName))
        {
            return false;
        }

        var normalizedName = mainClassName.Replace('/', '.');
        var type = buildResult.Assembly.GetType(normalizedName, throwOnError: false);
        return type is not null && TryInvokeEntryPoint(buildResult, type, out result);
    }

    private static bool TryInvokeEntryPoint(
        JavaJarAssemblyBuildResult buildResult,
        Type type,
        out object? result)
    {
        result = null;

        foreach (var methodName in new[] { "main", "Main", "run", "Run", "evaluate", "Evaluate" })
        {
            var stringArgsMethod = type.GetMethod(
                methodName,
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static,
                binder: null,
                types: new[] { typeof(string[]) },
                modifiers: null);

            if (stringArgsMethod is not null)
            {
                ThrowIfMethodTranslationFailed(buildResult, type, stringArgsMethod);
                result = InvokeStaticMethod(stringArgsMethod, new object?[] { Array.Empty<string>() });
                return true;
            }

            var zeroArgMethod = type.GetMethod(
                methodName,
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static,
                binder: null,
                types: Type.EmptyTypes,
                modifiers: null);

            if (zeroArgMethod is not null)
            {
                ThrowIfMethodTranslationFailed(buildResult, type, zeroArgMethod);
                result = InvokeStaticMethod(zeroArgMethod, null);
                return true;
            }
        }

        return false;
    }

    private static void ThrowIfMethodTranslationFailed(
        JavaJarAssemblyBuildResult buildResult,
        Type type,
        MethodInfo method)
    {
        var ownerInternalName = type.FullName?.Replace('.', '/');
        if (string.IsNullOrWhiteSpace(ownerInternalName))
        {
            return;
        }

        var methodKey = $"{ownerInternalName}::{method.Name}{BuildJavaMethodDescriptor(method)}";
        if (!buildResult.FailedMethods.TryGetValue(methodKey, out var failure))
        {
            failure = buildResult.FailedMethods
                .FirstOrDefault(pair => pair.Key.StartsWith($"{ownerInternalName}::{method.Name}(", StringComparison.Ordinal))
                .Value;

            if (failure is null)
            {
                return;
            }
        }

        throw new InvalidOperationException(
            $"Java method translation failed for entry point '{methodKey}'. See inner exception for details.",
            failure);
    }

    private static string BuildJavaMethodDescriptor(MethodInfo method)
    {
        var parameters = string.Concat(method.GetParameters().Select(parameter => ToJavaDescriptor(parameter.ParameterType)));
        return $"({parameters}){ToJavaDescriptor(method.ReturnType)}";
    }

    private static string ToJavaDescriptor(Type type)
    {
        if (type == typeof(void))
        {
            return "V";
        }

        if (type == typeof(bool))
        {
            return "Z";
        }

        if (type == typeof(byte))
        {
            return "B";
        }

        if (type == typeof(char))
        {
            return "C";
        }

        if (type == typeof(short))
        {
            return "S";
        }

        if (type == typeof(int))
        {
            return "I";
        }

        if (type == typeof(long))
        {
            return "J";
        }

        if (type == typeof(float))
        {
            return "F";
        }

        if (type == typeof(double))
        {
            return "D";
        }

        if (type.IsArray)
        {
            return $"[{ToJavaDescriptor(type.GetElementType()!)}";
        }

        if (type == typeof(string))
        {
            return "Ljava/lang/String;";
        }

        return $"L{(type.FullName ?? type.Name).Replace('.', '/')};";
    }

    private static object? InvokeStaticMethod(MethodInfo method, object?[]? args)
    {
        var invocationResult = method.Invoke(null, args);
        return method.ReturnType == typeof(void) ? null : invocationResult;
    }

    private static string? TryGetManifestValue(byte[] manifestBytes, string key)
    {
        var manifest = Encoding.UTF8.GetString(manifestBytes);
        foreach (var line in manifest.Split(["\r\n", "\n"], StringSplitOptions.None))
        {
            if (line.StartsWith($"{key}:", StringComparison.OrdinalIgnoreCase))
            {
                return line[(key.Length + 1)..].Trim();
            }
        }

        return null;
    }

    private static byte[] ReadAllBytes(Stream script)
    {
        if (script is MemoryStream memoryStream && memoryStream.TryGetBuffer(out var buffer))
        {
            var length = checked((int)memoryStream.Length);
            var copy = new byte[length];
            Array.Copy(buffer.Array!, buffer.Offset, copy, 0, length);
            return copy;
        }

        if (script.CanSeek)
        {
            script.Position = 0;
        }

        using var memory = new MemoryStream();
        script.CopyTo(memory);
        return memory.ToArray();
    }

    private static string CombineModulePath(string moduleName, string relativePath) =>
        string.IsNullOrWhiteSpace(relativePath) ? moduleName : $"{moduleName}.{relativePath}";

    private enum JavaArtifactKind
    {
        Jar,
        Class
    }

    private sealed record JavaArtifact(JavaArtifactKind Kind, byte[] Bytes, string SourceName)
    {
        public static JavaArtifact Read(Stream stream)
        {
            var bytes = ReadAllBytes(stream);
            if (bytes.Length < 4)
            {
                throw new InvalidDataException("Java artifact is too small to determine its format.");
            }

            return IsJar(bytes)
                ? new JavaArtifact(JavaArtifactKind.Jar, bytes, "artifact.jar")
                : IsClass(bytes)
                    ? new JavaArtifact(JavaArtifactKind.Class, bytes, "artifact.class")
                    : throw new InvalidDataException("Unsupported Java artifact. Expected a .jar/.zip or .class stream.");
        }

        private static bool IsJar(byte[] bytes) =>
            bytes[0] == (byte)'P' && bytes[1] == (byte)'K';

        private static bool IsClass(byte[] bytes) =>
            bytes[0] == 0xCA && bytes[1] == 0xFE && bytes[2] == 0xBA && bytes[3] == 0xBE;
    }
}
