using System.Reflection;
using System.Runtime.Loader;
using System.Runtime.InteropServices;
using System.Text.Json;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.Compression;
using IgdrasilManagedBootstrap;

var baseDirectory = ResolveLaunchBaseDirectory();
var configuration = LoadConfiguration(baseDirectory);

var bundlePath = Path.Combine(baseDirectory, configuration.BundleFile);
var loadedAssemblies = LoadAssemblies(bundlePath, configuration.BundleSecret, configuration.BundleEncrypted);
var assemblyMap = loadedAssemblies
    .Where(assembly => !string.IsNullOrWhiteSpace(assembly.GetName().Name))
    .ToDictionary(assembly => assembly.GetName().Name!, StringComparer.OrdinalIgnoreCase);

RegisterAssemblyResolver(assemblyMap, baseDirectory);

var entryAssembly = ResolveEntryAssembly(configuration, loadedAssemblies);
ApplyWindowOverrides(configuration);

if (TryRunGameLoader(configuration, entryAssembly))
    return;

var entryMethod = ResolveEntryMethod(configuration, entryAssembly);

var parameters = entryMethod.GetParameters();
var result = parameters.Length == 0
    ? entryMethod.Invoke(null, null)
    : entryMethod.Invoke(null, [args]);

if (result is Task task)
    await task;

static BootstrapConfiguration LoadConfiguration(string baseDirectory)
{
    var embedded = LoadEmbeddedConfiguration();
    var configPath = Path.Combine(baseDirectory, "managed-bootstrap.config.json");
    if (!File.Exists(configPath))
        return embedded;

    var json = File.ReadAllText(configPath);
    var fileConfiguration = JsonSerializer.Deserialize<BootstrapConfiguration>(json, new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    }) ?? throw new InvalidOperationException("Managed bootstrap configuration is invalid.");

    return MergeConfiguration(embedded, fileConfiguration);
}

static string ResolveLaunchBaseDirectory()
{
    const string launchBaseDirectoryEnv = "IGDRASIL_LAUNCH_BASE_DIRECTORY";
    var configuredBaseDirectory = Environment.GetEnvironmentVariable(launchBaseDirectoryEnv);
    if (!string.IsNullOrWhiteSpace(configuredBaseDirectory))
        return configuredBaseDirectory;

    var embeddedType = Assembly.GetExecutingAssembly().GetType("IgdrasilManagedBootstrap.EmbeddedBootstrapConfiguration");
    var relativePath = embeddedType?.GetProperty("LaunchBaseRelativePath", BindingFlags.Public | BindingFlags.Static)?.GetValue(null) as string;
    return string.IsNullOrWhiteSpace(relativePath)
        ? AppContext.BaseDirectory
        : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, relativePath));
}

static BootstrapConfiguration LoadEmbeddedConfiguration()
{
    var bootstrapAssembly = Assembly.GetExecutingAssembly();
    var embeddedConfigurationType = bootstrapAssembly.GetType("IgdrasilManagedBootstrap.EmbeddedBootstrapConfiguration");
    var createMethod = embeddedConfigurationType?.GetMethod("Create", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);

    return createMethod?.Invoke(null, null) as BootstrapConfiguration
           ?? new BootstrapConfiguration();
}

static BootstrapConfiguration MergeConfiguration(BootstrapConfiguration embedded, BootstrapConfiguration fileConfiguration)
{
    return new BootstrapConfiguration
    {
        BundleFile = string.IsNullOrWhiteSpace(fileConfiguration.BundleFile) ? embedded.BundleFile : fileConfiguration.BundleFile,
        BundleSecret = string.IsNullOrWhiteSpace(fileConfiguration.BundleSecret) ? embedded.BundleSecret : fileConfiguration.BundleSecret,
        BundleEncrypted = fileConfiguration.BundleEncrypted,
        EntryAssembly = string.IsNullOrWhiteSpace(fileConfiguration.EntryAssembly) ? embedded.EntryAssembly : fileConfiguration.EntryAssembly,
        WindowTitle = string.IsNullOrWhiteSpace(fileConfiguration.WindowTitle) ? embedded.WindowTitle : fileConfiguration.WindowTitle,
        WindowWidth = fileConfiguration.WindowWidth ?? embedded.WindowWidth,
        WindowHeight = fileConfiguration.WindowHeight ?? embedded.WindowHeight,
        GameLoaderType = string.IsNullOrWhiteSpace(fileConfiguration.GameLoaderType) ? embedded.GameLoaderType : fileConfiguration.GameLoaderType,
        EntryType = string.IsNullOrWhiteSpace(fileConfiguration.EntryType) ? embedded.EntryType : fileConfiguration.EntryType,
        EntryMethod = string.IsNullOrWhiteSpace(fileConfiguration.EntryMethod) ? embedded.EntryMethod : fileConfiguration.EntryMethod
    };
}

static void ApplyWindowOverrides(BootstrapConfiguration configuration)
{
    if (!string.IsNullOrWhiteSpace(configuration.WindowTitle))
        AppContext.SetData("Igdrasil.WindowTitle", configuration.WindowTitle);

    if (configuration.WindowWidth is int width && width > 0)
        AppContext.SetData("Igdrasil.WindowWidth", width);

    if (configuration.WindowHeight is int height && height > 0)
        AppContext.SetData("Igdrasil.WindowHeight", height);
}

static IReadOnlyList<Assembly> LoadAssemblies(string filePath, string secret, bool encrypted)
{
    using var stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
    using var dataStream = OpenBundlePayload(stream, secret, encrypted);
    using var reader = new BinaryReader(dataStream);

    var assemblyCount = reader.ReadInt32();
    var assemblies = new List<Assembly>(assemblyCount);
    for (var i = 0; i < assemblyCount; i++)
    {
        var size = reader.ReadInt32();
        var assemblyBytes = reader.ReadBytes(size);
        if (assemblyBytes.Length != size)
            throw new EndOfStreamException($"Assembly bundle is truncated while reading entry {i}.");

        assemblies.Add(Assembly.Load(assemblyBytes));
    }

    return assemblies;
}

static Stream OpenBundlePayload(Stream source, string secret, bool encrypted)
{
    if (!encrypted)
        return CompressionHelper.Decompress(source, CompressionMethod.Brotli);

    using var decrypted = EncryptionHelper.AesDecrypt(
        source,
        EncryptionHelper.AesCreateKey(secret),
        EncryptionHelper.AesCreateIV(secret));
    decrypted.Position = 0;
    return CompressionHelper.Decompress(decrypted, CompressionMethod.Brotli);
}

static void RegisterAssemblyResolver(IReadOnlyDictionary<string, Assembly> assemblies, string baseDirectory)
{
    AssemblyLoadContext.Default.Resolving += (_, assemblyName) =>
    {
        return assemblyName.Name is not null && assemblies.TryGetValue(assemblyName.Name, out var assembly)
            ? assembly
            : null;
    };

    // Assembly.Load(byte[]) creates separate contexts. Native imports from these assemblies
    // must also be able to find the game's libraries when the apphost lives in runtime/.
    foreach (var context in assemblies.Values.Select(AssemblyLoadContext.GetLoadContext)
                 .Append(AssemblyLoadContext.Default).Distinct())
    {
        if (context is not null)
            context.ResolvingUnmanagedDll += (_, name) =>
            {
                var candidates = OperatingSystem.IsWindows()
                    ? new[] { name, name + ".dll" }
                    : new[] { name, name + ".so", "lib" + name + ".so" };
                foreach (var candidate in candidates)
                    if (NativeLibrary.TryLoad(Path.Combine(baseDirectory, candidate), out var handle)) return handle;
                return IntPtr.Zero;
            };
    }
}

static Assembly ResolveEntryAssembly(BootstrapConfiguration configuration, IReadOnlyList<Assembly> loadedAssemblies)
{
    if (string.IsNullOrWhiteSpace(configuration.EntryAssembly))
        throw new InvalidOperationException("Managed bootstrap configuration does not define an entry assembly.");

    return loadedAssemblies.FirstOrDefault(assembly =>
               string.Equals(assembly.GetName().Name, configuration.EntryAssembly, StringComparison.OrdinalIgnoreCase))
           ?? AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(assembly =>
               string.Equals(assembly.GetName().Name, configuration.EntryAssembly, StringComparison.OrdinalIgnoreCase))
           ?? throw new InvalidOperationException(
               $"Entry assembly '{configuration.EntryAssembly}' was not found in the bundled assemblies.");
}

static bool TryRunGameLoader(BootstrapConfiguration configuration, Assembly entryAssembly)
{
    var loaderTypes = entryAssembly.GetTypes()
        .Where(type =>
            typeof(IGameLoader).IsAssignableFrom(type)
            && type is { IsAbstract: false, IsInterface: false })
        .ToArray();

    if (loaderTypes.Length == 0)
        return false;

    Type loaderType;
    if (!string.IsNullOrWhiteSpace(configuration.GameLoaderType))
    {
        loaderType = loaderTypes.FirstOrDefault(type =>
                         string.Equals(type.FullName, configuration.GameLoaderType, StringComparison.Ordinal))
                     ?? throw new InvalidOperationException(
                         $"Configured game loader '{configuration.GameLoaderType}' was not found.");
    }
    else if (loaderTypes.Length == 1)
    {
        loaderType = loaderTypes[0];
    }
    else
    {
        var availableTypes = string.Join(", ", loaderTypes.Select(type => type.FullName));
        throw new InvalidOperationException(
            $"Multiple IGameLoader implementations were found. Configure gameLoaderType. Available: {availableTypes}");
    }

    var loader = Activator.CreateInstance(loaderType) as IGameLoader
        ?? throw new InvalidOperationException(
            $"Game loader '{loaderType.FullName}' could not be instantiated.");

    loader.Initialize();
    return true;
}

static MethodInfo ResolveEntryMethod(BootstrapConfiguration configuration, Assembly entryAssembly)
{
    if (!string.IsNullOrWhiteSpace(configuration.EntryType))
    {
        var entryType = entryAssembly.GetType(configuration.EntryType, throwOnError: true, ignoreCase: false)
            ?? throw new InvalidOperationException($"Entry type '{configuration.EntryType}' was not found.");
        var entryMethodName = string.IsNullOrWhiteSpace(configuration.EntryMethod)
            ? "Main"
            : configuration.EntryMethod;

        return entryType.GetMethod(entryMethodName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
               ?? throw new InvalidOperationException(
                   $"Entry method '{configuration.EntryType}.{entryMethodName}' was not found.");
    }

    return entryAssembly.EntryPoint
           ?? throw new InvalidOperationException(
               $"Assembly '{entryAssembly.GetName().Name}' does not have an entry point.");
}
