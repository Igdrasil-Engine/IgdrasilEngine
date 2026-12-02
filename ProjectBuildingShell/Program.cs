using CommandLine;
using Pastel;
using System.Drawing;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using IgdrasilEngine.Editor.Build;
using IgdrasilEngine.Engine;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

return await Parser.Default
    .ParseArguments<BuildCommand, RunCommand, BuildRunCommand, BundleAssembliesCommand, RawHostCommand>(args)
    .MapResult(
        (BuildCommand command) => RunBuildAsync(command),
        (RunCommand command) => RunProjectAsync(command),
        (BuildRunCommand command) => RunBuildAndLaunchAsync(command),
        (BundleAssembliesCommand command) => RunBundleAssembliesAsync(command),
        (RawHostCommand command) => Task.FromResult(RunRawHostAsync(command)),
        _ => Task.FromResult(1)
    );

static async Task<int> RunBuildAsync(BuildCommand command)
{
    var progress = new Progress<string>(message =>
        Console.WriteLine($"[build] {message}".Pastel(Color.LightSkyBlue)));

    try
    {
        var result = await BuildProjectAsync(command, progress);
        foreach (var target in result.TargetResults)
            Console.WriteLine($"{target.RuntimeIdentifier}: {target.DistributionDirectory}".Pastel(Color.LightGreen));
        Console.WriteLine($"Distribution: {result.DistributionDirectory}".Pastel(Color.LightGreen));
        if (result.AssemblyBundlePath is not null)
            Console.WriteLine($"Assembly bundle: {result.AssemblyBundlePath}".Pastel(Color.LightGreen));
        if (result.BootloaderPath is not null)
            Console.WriteLine($"Bootloader: {result.BootloaderPath}".Pastel(Color.LightGreen));

        return 0;
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine(ex.Message.Pastel(Color.IndianRed));
        return 1;
    }
}

static async Task<int> RunProjectAsync(RunCommand command)
{
    try
    {
        if (!string.IsNullOrWhiteSpace(command.Project))
            return await RunRawProjectAsync(command);

        if (string.IsNullOrWhiteSpace(command.Distribution))
            throw new InvalidOperationException("Specify either --distribution for packaged launch or --project for raw project launch.");

        var launchPath = ResolveLaunchPath(command.Distribution, command.BootloaderName, command.BootstrapName);
        LaunchArtifact(launchPath);
        Console.WriteLine($"Launched: {launchPath}".Pastel(Color.LightGreen));
        return 0;
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine(ex.Message.Pastel(Color.IndianRed));
        return 1;
    }
}

static async Task<int> RunBuildAndLaunchAsync(BuildRunCommand command)
{
    var progress = new Progress<string>(message =>
        Console.WriteLine($"[build] {message}".Pastel(Color.LightSkyBlue)));

    try
    {
        var result = await BuildProjectAsync(command, progress);
        if (result.TargetResults.Count > 0)
            result = result.TargetResults.FirstOrDefault(target => target.RuntimeIdentifier == System.Runtime.InteropServices.RuntimeInformation.RuntimeIdentifier)
                     ?? throw new InvalidOperationException("Build succeeded, but no target matches this host for build-run. Use build or include the host target.");
        var launchPath = result.BootloaderPath
                         ?? result.BootstrapPath
                         ?? ResolveLaunchPath(
                             result.DistributionDirectory,
                             command.BootloaderName,
                             command.BootstrapName);

        LaunchArtifact(launchPath);
        Console.WriteLine($"Launched: {launchPath}".Pastel(Color.LightGreen));
        return 0;
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine(ex.Message.Pastel(Color.IndianRed));
        return 1;
    }
}

static Task<int> RunBundleAssembliesAsync(BundleAssembliesCommand command)
{
    try
    {
        var bundler = new ProjectAssemblyBundler();
        var result = bundler.Bundle(new AssemblyBundleRequest
        {
            InputDirectory = Path.GetFullPath(command.Input),
            OutputFilePath = Path.GetFullPath(command.Output),
            Secret = command.Secret,
            Encrypt = !command.DisableEncryption
        });

        Console.WriteLine($"Assembly bundle: {result.OutputFilePath}".Pastel(Color.LightGreen));
        Console.WriteLine($"Bundled: {result.BundledAssemblies.Count}".Pastel(Color.LightGreen));
        return Task.FromResult(0);
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine(ex.Message.Pastel(Color.IndianRed));
        return Task.FromResult(1);
    }
}

static async Task<ProjectBuildResult> BuildProjectAsync(BuildOptions options, IProgress<string> progress)
{
    var projectRoot = Path.GetFullPath(options.ProjectRoot ?? Directory.GetCurrentDirectory());
    var targetProjectPath = Path.GetFullPath(options.Project);
    var artifactRoot = Path.GetFullPath(options.Output ?? Path.Combine(projectRoot, "artifacts", "game-build"));
    var stagingDirectory = Path.Combine(artifactRoot, "staging");
    var distributionDirectory = Path.Combine(artifactRoot, "dist");

    var pipeline = new ProjectBuildPipeline();
    return await pipeline.BuildAsync(new ProjectBuildRequest
    {
        ProjectRoot = projectRoot,
        TargetProjectPath = targetProjectPath,
        StagingDirectory = stagingDirectory,
        DistributionDirectory = distributionDirectory,
        BuildManifestPath = options.BuildManifest,
        Configuration = options.Configuration,
        Targets = options.Targets.Any() ? options.Targets.ToArray() : null,
        SelfContained = options.SelfContained,
        BundlePocl = options.BundlePocl,
        PoclDistributionDirectory = options.PoclDistribution,
        BundleSlangCompiler = options.BundleSlangCompiler,
        PrecompileShaders = options.PrecompileShaders,
        SlangDistributionDirectory = options.SlangDistributionDirectory,
        GameName = Path.GetFileNameWithoutExtension(targetProjectPath),
        WindowTitle = options.WindowTitle ?? string.Empty,
        WindowWidth = options.WindowWidth,
        WindowHeight = options.WindowHeight,
        BundleSecret = options.Secret,
        BootloaderName = options.BootloaderName,
        BootstrapAssemblyName = options.BootstrapName,
        AssemblyBundleName = options.BundleName,
        BuildBootloader = !options.SkipBootloader,
        PackAssets = !options.SkipAssets,
        BundleAssemblies = !options.SkipAssemblyBundle,
        EncryptAssemblyBundle = !options.DisableEncryption
    }, progress);
}

static async Task<int> RunRawProjectAsync(RunCommand command)
{
    IProgress<string> progress = new Progress<string>(message =>
        Console.WriteLine($"[run] {message}".Pastel(Color.LightSkyBlue)));

    var targetProjectPath = Path.GetFullPath(command.Project!);
    var projectDirectory = Path.GetDirectoryName(targetProjectPath)
                           ?? throw new InvalidOperationException("Project directory could not be resolved.");
    var rawOutputDirectory = ResolveRawOutputDirectory(command, projectDirectory, targetProjectPath);

    if (!command.NoBuild)
    {
        progress.Report($"Building raw project output into '{rawOutputDirectory}'...");
        Directory.CreateDirectory(rawOutputDirectory);

        await RunProcessAsync(
            "dotnet",
            [
                "build",
                targetProjectPath,
                "-c", command.Configuration,
                "-o", rawOutputDirectory,
                "-p:CopyLocalLockFileAssemblies=true"
            ],
            projectDirectory,
            progress);
    }
    else if (!Directory.Exists(rawOutputDirectory))
    {
        throw new DirectoryNotFoundException(
            $"Raw output directory '{rawOutputDirectory}' was not found. Run without --no-build first or specify --output.");
    }

    var entryAssemblyName = Path.GetFileNameWithoutExtension(targetProjectPath);
    var entryAssemblyPath = Path.Combine(rawOutputDirectory, $"{entryAssemblyName}.dll");
    if (!File.Exists(entryAssemblyPath))
        throw new FileNotFoundException("Built game assembly was not found for raw launch.", entryAssemblyPath);

    var manifest = LoadRunManifest(command, targetProjectPath, rawOutputDirectory);
    var runtimeFiles = await ForgeRuntimeDeployment.CopyAsync(new ProjectBuildRequest
    {
        TargetProjectPath = targetProjectPath,
        ProjectRoot = Directory.GetCurrentDirectory(),
        StagingDirectory = rawOutputDirectory,
        DistributionDirectory = rawOutputDirectory,
        Configuration = command.Configuration,
        UseForgeRuntime = manifest?.UseForgeRuntime ?? true,
        BifrostNativeLibraryPath = manifest?.BifrostNativeLibraryPath
    }, progress);
    if (runtimeFiles.Count > 0)
        progress.Report($"Deployed Forge native runtime: {string.Join(", ", runtimeFiles.Select(Path.GetFileName))}");
    PrepareRawAssets(manifest, targetProjectPath, rawOutputDirectory, progress);

    if (command.WaitForDebugger)
    {
        Console.WriteLine("Running raw host in-process for debugger-friendly launch.".Pastel(Color.LightGreen));
        await ExecuteRawHostAsync(
            entryAssemblyPath,
            rawOutputDirectory,
            string.IsNullOrWhiteSpace(command.WindowTitle)
                ? manifest?.WindowTitle ?? manifest?.GameName ?? entryAssemblyName
                : command.WindowTitle,
            command.WindowWidth ?? manifest?.WindowWidth,
            command.WindowHeight ?? manifest?.WindowHeight,
            waitForDebugger: !Debugger.IsAttached);
        return 0;
    }

    Console.WriteLine("Running raw host in-process.".Pastel(Color.LightGreen));
    await ExecuteRawHostAsync(
        entryAssemblyPath,
        rawOutputDirectory,
        string.IsNullOrWhiteSpace(command.WindowTitle)
            ? manifest?.WindowTitle ?? manifest?.GameName ?? entryAssemblyName
            : command.WindowTitle,
        command.WindowWidth ?? manifest?.WindowWidth,
        command.WindowHeight ?? manifest?.WindowHeight,
        waitForDebugger: false);
    Console.WriteLine($"Launched raw project: {entryAssemblyPath}".Pastel(Color.LightGreen));
    return 0;
}

static string ResolveLaunchPath(string distributionDirectory, string bootloaderName, string bootstrapName)
{
    if (!OperatingSystem.IsWindows())
    {
        var linuxLauncher = Path.Combine(Path.GetFullPath(distributionDirectory), bootloaderName);
        if (File.Exists(linuxLauncher)) return linuxLauncher;
    }
    var distPath = Path.GetFullPath(distributionDirectory);
    var portableBootstrap = Path.Combine(distPath, "runtime", bootstrapName + (OperatingSystem.IsWindows() ? ".exe" : ""));
    var bootloaderPath = Path.Combine(distPath, $"{bootloaderName}.exe");
    if (File.Exists(bootloaderPath))
        return bootloaderPath;

    if (File.Exists(portableBootstrap))
        return portableBootstrap;

    var bootstrapPath = Path.Combine(distPath, $"{bootstrapName}.dll");
    if (File.Exists(bootstrapPath))
        return bootstrapPath;

    throw new FileNotFoundException(
        $"No launch artifact was found in '{distPath}'. Expected '{bootloaderName}.exe' or '{bootstrapName}.dll'.");
}

static void LaunchArtifact(string artifactPath)
{
    var fullPath = Path.GetFullPath(artifactPath);
    var extension = Path.GetExtension(fullPath);

    var startInfo = extension.Equals(".dll", StringComparison.OrdinalIgnoreCase)
        ? new System.Diagnostics.ProcessStartInfo("dotnet", $"\"{fullPath}\"")
        : new System.Diagnostics.ProcessStartInfo(fullPath);

    startInfo.UseShellExecute = true;
    var process = System.Diagnostics.Process.Start(startInfo);
    if (process is null)
        throw new InvalidOperationException($"Failed to launch '{fullPath}'.");
}

static string ResolveRawOutputDirectory(RunCommand command, string projectDirectory, string targetProjectPath)
{
    if (!string.IsNullOrWhiteSpace(command.Output))
        return Path.GetFullPath(command.Output);

    var projectName = Path.GetFileNameWithoutExtension(targetProjectPath);
    return Path.Combine(projectDirectory, "bin", "raw-run", command.Configuration, projectName);
}

static ProjectBuildManifest? LoadRunManifest(RunCommand command, string targetProjectPath, string rawOutputDirectory)
{
    var loader = new ProjectBuildManifestLoader();
    var manifestPath = loader.ResolveManifestPath(new ProjectBuildRequest
    {
        TargetProjectPath = targetProjectPath,
        ProjectRoot = Directory.GetCurrentDirectory(),
        StagingDirectory = rawOutputDirectory,
        DistributionDirectory = rawOutputDirectory,
        BuildManifestPath = command.BuildManifest
    });

    return loader.Load(manifestPath);
}

static int RunRawHostAsync(RawHostCommand command)
{
    try
    {
        ExecuteRawHostAsync(
                Path.GetFullPath(command.Assembly),
                Path.GetFullPath(command.WorkingDirectory),
                command.WindowTitle,
                command.WindowWidth,
                command.WindowHeight,
                command.WaitForDebugger)
            .GetAwaiter()
            .GetResult();
        return 0;
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine(ex.Message.Pastel(Color.IndianRed));
        return 1;
    }
}

static async Task ExecuteRawHostAsync(
    string entryAssemblyPath,
    string workingDirectory,
    string? windowTitle,
    int? windowWidth,
    int? windowHeight,
    bool waitForDebugger)
{
    if (waitForDebugger)
    {
        Console.WriteLine("Waiting for debugger attach...".Pastel(Color.LightSkyBlue));
        while (!Debugger.IsAttached)
            Thread.Sleep(200);
    }

    if (!string.IsNullOrWhiteSpace(windowTitle))
        AppContext.SetData("Igdrasil.WindowTitle", windowTitle);

    if (windowWidth is int width && width > 0)
        AppContext.SetData("Igdrasil.WindowWidth", width);

    if (windowHeight is int height && height > 0)
        AppContext.SetData("Igdrasil.WindowHeight", height);

    Directory.SetCurrentDirectory(workingDirectory);
    await LaunchRawManagedAssemblyAsync(entryAssemblyPath, Path.GetDirectoryName(entryAssemblyPath)!);
}

static void PrepareRawAssets(
    ProjectBuildManifest? manifest,
    string targetProjectPath,
    string rawOutputDirectory,
    IProgress<string> progress)
{
    var packAssets = manifest?.PackAssets ?? true;
    if (!packAssets)
    {
        progress.Report("Asset packing skipped for raw run.");
        return;
    }

    Directory.CreateDirectory(rawOutputDirectory);
    var projectDirectory = Path.GetDirectoryName(targetProjectPath)
                           ?? Directory.GetCurrentDirectory();
    var assetDirectory = manifest?.AssetDirectory;
    if (string.IsNullOrWhiteSpace(assetDirectory))
        assetDirectory = Path.Combine(projectDirectory, "Assets");
    else if (!Path.IsPathRooted(assetDirectory))
        assetDirectory = Path.Combine(projectDirectory, assetDirectory);

    var rootBundleName = string.IsNullOrWhiteSpace(manifest?.RootAssetBundleName)
        ? "root.bin"
        : manifest.RootAssetBundleName;
    var outputPath = Path.Combine(rawOutputDirectory, rootBundleName);
    var packager = new ProjectAssetPackager();

    if (Directory.Exists(assetDirectory))
    {
        packager.Pack(new AssetPackRequest
        {
            AssetDirectory = assetDirectory,
            OutputDirectory = rawOutputDirectory,
            RootBundleName = rootBundleName,
            PackingRules = manifest?.AssetPackingRules ?? []
        });
        progress.Report($"Packed raw assets from '{assetDirectory}' into '{outputPath}'.");
        return;
    }

    packager.Pack(new AssetPackRequest
    {
        AssetDirectory = assetDirectory,
        OutputDirectory = rawOutputDirectory,
        RootBundleName = rootBundleName,
        PackingRules = manifest?.AssetPackingRules ?? []
    });
    progress.Report($"Asset directory '{assetDirectory}' was not found. Created empty root bundle '{outputPath}'.");
}

static async Task LaunchRawManagedAssemblyAsync(string entryAssemblyPath, string assemblyDirectory)
{
    var assemblyMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    foreach (var dllPath in Directory.GetFiles(assemblyDirectory, "*.dll", SearchOption.TopDirectoryOnly))
    {
        var assemblyName = Path.GetFileNameWithoutExtension(dllPath);
        if (!string.IsNullOrWhiteSpace(assemblyName))
            assemblyMap[assemblyName] = dllPath;
    }

    AssemblyLoadContext.Default.Resolving += ResolveAssembly;
    try
    {
        var entryAssembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(entryAssemblyPath);
        if (TryRunGameLoader(entryAssembly))
            return;

        var entryPoint = entryAssembly.EntryPoint
                         ?? throw new InvalidOperationException(
                             $"Assembly '{entryAssembly.GetName().Name}' does not define an entry point and no IGameLoader implementation was found.");

        var parameters = entryPoint.GetParameters();
        var result = parameters.Length == 0
            ? entryPoint.Invoke(null, null)
            : entryPoint.Invoke(null, [Array.Empty<string>()]);

        if (result is Task task)
            await task;
    }
    finally
    {
        AssemblyLoadContext.Default.Resolving -= ResolveAssembly;
    }

    Assembly? ResolveAssembly(AssemblyLoadContext _, AssemblyName name)
    {
        if (name.Name is null || !assemblyMap.TryGetValue(name.Name, out var path) || !File.Exists(path))
            return null;

        return AssemblyLoadContext.Default.LoadFromAssemblyPath(path);
    }
}

static bool TryRunGameLoader(Assembly entryAssembly)
{
    var loaderTypes = entryAssembly.GetTypes()
        .Where(type =>
            typeof(IGameLoader).IsAssignableFrom(type)
            && type is { IsAbstract: false, IsInterface: false })
        .ToArray();

    if (loaderTypes.Length == 0)
        return false;

    if (loaderTypes.Length > 1)
    {
        var availableTypes = string.Join(", ", loaderTypes.Select(type => type.FullName));
        throw new InvalidOperationException(
            $"Multiple IGameLoader implementations were found for raw launch. Narrow it down before using direct run. Available: {availableTypes}");
    }

    var loader = Activator.CreateInstance(loaderTypes[0]) as IGameLoader
                 ?? throw new InvalidOperationException(
                     $"Game loader '{loaderTypes[0].FullName}' could not be instantiated.");

    loader.Initialize();
    return true;
}

static async Task RunProcessAsync(
    string fileName,
    IReadOnlyList<string> arguments,
    string workingDirectory,
    IProgress<string>? progress = null,
    CancellationToken cancellationToken = default)
{
    var startInfo = new System.Diagnostics.ProcessStartInfo
    {
        FileName = fileName,
        WorkingDirectory = workingDirectory,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        StandardOutputEncoding = Encoding.UTF8,
        StandardErrorEncoding = Encoding.UTF8,
        UseShellExecute = false,
        CreateNoWindow = true
    };

    foreach (var argument in arguments)
        startInfo.ArgumentList.Add(argument);

    using var process = new System.Diagnostics.Process
    {
        StartInfo = startInfo,
        EnableRaisingEvents = true
    };

    process.Start();

    var outputTask = ForwardProcessStreamAsync(process.StandardOutput, progress, cancellationToken);
    var errorTask = ForwardProcessStreamAsync(process.StandardError, progress, cancellationToken);
    await process.WaitForExitAsync(cancellationToken);
    await Task.WhenAll(outputTask, errorTask);

    if (process.ExitCode != 0)
    {
        var commandLine = string.Join(" ", [fileName, .. arguments.Select(QuoteArgument)]);
        throw new InvalidOperationException($"Process '{commandLine}' failed with exit code {process.ExitCode}.");
    }
}

static async Task ForwardProcessStreamAsync(
    StreamReader reader,
    IProgress<string>? progress,
    CancellationToken cancellationToken)
{
    while (!reader.EndOfStream)
    {
        var line = await reader.ReadLineAsync(cancellationToken);
        if (!string.IsNullOrWhiteSpace(line))
            progress?.Report(line);
    }
}

static string QuoteArgument(string value)
{
    if (string.IsNullOrWhiteSpace(value) || value.Contains(' '))
        return $"\"{value}\"";

    return value;
}

internal abstract class BuildOptions
{
    [Option("bundle-pocl", HelpText = "true or false: package PoCL and its CPU OpenCL dependencies.")]
    public bool? BundlePocl { get; set; }
    [Option("pocl-distribution", HelpText = "Complete unpacked PoCL runtime; supports $(RuntimeIdentifier).")]
    public string? PoclDistribution { get; set; }
    [Option("precompile-shaders", HelpText = "true or false: precompile Vulkan shader assets to SPIR-V during packing.")]
    public bool? PrecompileShaders { get; init; }
    [Option("bundle-slang-compiler", HelpText = "true or false: package Slang (defaults to enabled for Forge, including precompiled asset builds).")]
    public bool? BundleSlangCompiler { get; init; }
    [Option("slang-distribution", HelpText = "Unpacked local Slang release; supports $(RuntimeIdentifier). Otherwise the pinned official release is downloaded.")]
    public string? SlangDistributionDirectory { get; init; }
    [Option("self-contained", HelpText = "true or false: package a private .NET runtime; overrides selfContained in the manifest.")]
    public bool? SelfContained { get; init; }
    [Option("targets", Separator = ',', HelpText = "Override manifest targets, e.g. win-x64,linux-x64.")]
    public IEnumerable<string> Targets { get; init; } = [];
    [Option('p', "project", Required = true, HelpText = "Path to the game .csproj file.")]
    public required string Project { get; init; }

    [Option('r', "project-root", Required = false, HelpText = "Repository root that contains IgdrasilCore.")]
    public string? ProjectRoot { get; init; }

    [Option('o', "output", Required = false, HelpText = "Artifact output directory.")]
    public string? Output { get; init; }

    [Option("build-manifest", Required = false, HelpText = "Path to igdrasil.build.json or igdrasil.build.yaml.")]
    public string? BuildManifest { get; init; }

    [Option('c', "configuration", Required = false, Default = "Release", HelpText = "Build configuration.")]
    public string Configuration { get; init; } = "Release";

    [Option("secret", Required = false, HelpText = "Secret used to encrypt the assembly bundle.")]
    public string? Secret { get; init; }

    [Option("bootloader-name", Required = false, Default = "IgdrasilBootloader", HelpText = "Native bootloader executable name.")]
    public string BootloaderName { get; init; } = "IgdrasilBootloader";

    [Option("bootstrap-name", Required = false, Default = "IgdrasilManagedBootstrap", HelpText = "Managed bootstrap assembly name.")]
    public string BootstrapName { get; init; } = "IgdrasilManagedBootstrap";

    [Option("bundle-name", Required = false, Default = "assemblies.pack", HelpText = "Assembly bundle file name.")]
    public string BundleName { get; init; } = "assemblies.pack";

    [Option("window-title", Required = false, HelpText = "Overrides the default game window title.")]
    public string? WindowTitle { get; init; }

    [Option("window-width", Required = false, HelpText = "Overrides the default game window width.")]
    public int? WindowWidth { get; init; }

    [Option("window-height", Required = false, HelpText = "Overrides the default game window height.")]
    public int? WindowHeight { get; init; }

    [Option("skip-bootloader", Required = false, Default = false, HelpText = "Skips native bootloader generation.")]
    public bool SkipBootloader { get; init; }

    [Option("skip-assembly-bundle", Required = false, Default = false, HelpText = "Skips managed assembly bundling.")]
    public bool SkipAssemblyBundle { get; init; }

    [Option("skip-assets", Required = false, Default = false, HelpText = "Skips asset bundle generation.")]
    public bool SkipAssets { get; init; }

    [Option("disable-encryption", Required = false, Default = false, HelpText = "Writes the assembly bundle without encryption.")]
    public bool DisableEncryption { get; init; }
}

[Verb("build", HelpText = "Builds the game project through the Igdrasil build graph.")]
internal sealed class BuildCommand : BuildOptions
{
}

[Verb("build-run", HelpText = "Builds the game project and launches the produced runtime.")]
internal sealed class BuildRunCommand : BuildOptions
{
}

[Verb("run", HelpText = "Launches a previously built project distribution.")]
internal sealed class RunCommand
{
    [Option('d', "distribution", Required = false, HelpText = "Path to the dist directory for packaged launch.")]
    public string? Distribution { get; init; }

    [Option('p', "project", Required = false, HelpText = "Path to the game .csproj file for raw direct launch.")]
    public string? Project { get; init; }

    [Option('o', "output", Required = false, HelpText = "Raw launch build output directory.")]
    public string? Output { get; init; }

    [Option('c', "configuration", Required = false, Default = "Debug", HelpText = "Build configuration for raw direct launch.")]
    public string Configuration { get; init; } = "Debug";

    [Option("build-manifest", Required = false, HelpText = "Path to igdrasil.build.json or igdrasil.build.yaml for raw launch window settings.")]
    public string? BuildManifest { get; init; }

    [Option("window-title", Required = false, HelpText = "Overrides the default game window title for raw direct launch.")]
    public string? WindowTitle { get; init; }

    [Option("window-width", Required = false, HelpText = "Overrides the default game window width for raw direct launch.")]
    public int? WindowWidth { get; init; }

    [Option("window-height", Required = false, HelpText = "Overrides the default game window height for raw direct launch.")]
    public int? WindowHeight { get; init; }

    [Option("no-build", Required = false, Default = false, HelpText = "Uses an existing raw launch output directory without rebuilding the project.")]
    public bool NoBuild { get; init; }

    [Option("bootloader-name", Required = false, Default = "IgdrasilBootloader", HelpText = "Native bootloader executable name.")]
    public string BootloaderName { get; init; } = "IgdrasilBootloader";

    [Option("bootstrap-name", Required = false, Default = "IgdrasilManagedBootstrap", HelpText = "Managed bootstrap assembly name.")]
    public string BootstrapName { get; init; } = "IgdrasilManagedBootstrap";

    [Option("wait-for-debugger", Required = false, Default = false, HelpText = "Launches the raw host and waits until a debugger is attached before running the game.")]
    public bool WaitForDebugger { get; init; }
}

[Verb("bundle-assemblies", HelpText = "Bundles managed assemblies from a build output directory.")]
internal sealed class BundleAssembliesCommand
{
    [Option('i', "input", Required = true, HelpText = "Directory containing built assemblies.")]
    public required string Input { get; init; }

    [Option('o', "output", Required = true, HelpText = "Output path for the assembly bundle.")]
    public required string Output { get; init; }

    [Option("secret", Required = false, HelpText = "Secret used to encrypt the assembly bundle.")]
    public string? Secret { get; init; }

    [Option("disable-encryption", Required = false, Default = false, HelpText = "Writes the assembly bundle without encryption.")]
    public bool DisableEncryption { get; init; }
}

[Verb("raw-host", Hidden = true)]
internal sealed class RawHostCommand
{
    [Option("assembly", Required = true, HelpText = "Path to the built game assembly.")]
    public required string Assembly { get; init; }

    [Option("working-directory", Required = true, HelpText = "Working directory for raw game launch.")]
    public required string WorkingDirectory { get; init; }

    [Option("window-title", Required = false, HelpText = "Overrides the default game window title.")]
    public string? WindowTitle { get; init; }

    [Option("window-width", Required = false, HelpText = "Overrides the default game window width.")]
    public int? WindowWidth { get; init; }

    [Option("window-height", Required = false, HelpText = "Overrides the default game window height.")]
    public int? WindowHeight { get; init; }

    [Option("wait-for-debugger", Required = false, Default = false, HelpText = "Waits for debugger attach before loading the game assembly.")]
    public bool WaitForDebugger { get; init; }
}
