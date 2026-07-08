using DotJava;

namespace IgdrasilEngine.Engine.Scripting.Java;

public sealed class JavaJarModule : Module<JavaModuleInterface>
{
    private readonly JavaJarAssemblyBuildResult _buildResult;
    private readonly JavaJarArchive _jarArchive;
    private readonly string? _rootPath;

    public JavaJarModule(
        string moduleName,
        JavaJarAssemblyBuildResult buildResult,
        JavaJarArchive jarArchive,
        string? rootPath = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(moduleName);
        ArgumentNullException.ThrowIfNull(buildResult);
        ArgumentNullException.ThrowIfNull(jarArchive);

        Name = moduleName;
        _buildResult = buildResult;
        _jarArchive = jarArchive;
        _rootPath = rootPath;
    }

    public override string Name { get; }

    public override string Description => $"Java JAR module '{Name}' loaded through DotJava.";

    public override void Initialize(JavaModuleInterface moduleInterface)
    {
        ArgumentNullException.ThrowIfNull(moduleInterface);

        moduleInterface.RegisterValue("assembly", _buildResult.Assembly);
        moduleInterface.RegisterValue("resources", _buildResult.Resources);
        moduleInterface.RegisterValue("compiledMethods", _buildResult.CompiledMethods);
        moduleInterface.RegisterValue("failedMethods", _buildResult.FailedMethods);

        foreach (var (internalName, type) in _buildResult.Types.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            var relativePath = BuildTypePath(_rootPath, internalName);
            moduleInterface.RegisterClass(relativePath, type);
        }

        foreach (var (resourcePath, bytes) in _jarArchive.Resources.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            moduleInterface.RegisterValue(BuildResourcePath(_rootPath, resourcePath), bytes);
        }
    }

    private static string BuildTypePath(string? rootPath, string internalName)
    {
        var normalizedTypePath = internalName.Replace('/', '.').Replace('$', '.');
        return string.IsNullOrWhiteSpace(rootPath) ? normalizedTypePath : $"{rootPath}.{normalizedTypePath}";
    }

    private static string BuildResourcePath(string? rootPath, string resourcePath)
    {
        var normalizedResourcePath = $"resources.{resourcePath.Replace('/', '.')}";
        return string.IsNullOrWhiteSpace(rootPath) ? normalizedResourcePath : $"{rootPath}.{normalizedResourcePath}";
    }
}
