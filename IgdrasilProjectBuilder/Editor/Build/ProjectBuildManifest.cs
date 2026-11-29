namespace IgdrasilEngine.Editor.Build;

public sealed class ProjectBuildManifest
{
    /// <summary>Target runtime identifiers, currently win-x64 and linux-x64.</summary>
    public string[]? Targets { get; init; }
    /// <summary>Optional WSL distribution used for Linux native compilation from Windows.</summary>
    public string? WslDistribution { get; init; }
    /// <summary>Packages a private .NET runtime for each target when enabled.</summary>
    public bool? SelfContained { get; init; }
    /// <summary>Packages PoCL for automatic CPU OpenCL fallback. Defaults to false.</summary>
    public bool? BundlePocl { get; init; }
    /// <summary>Optional complete local PoCL runtime, supporting $(RuntimeIdentifier).</summary>
    public string? PoclDistributionDirectory { get; init; }
    /// <summary>Packages Slang; defaults to enabled for Forge builds without shader precompilation.</summary>
    public bool? BundleSlangCompiler { get; init; }
    /// <summary>Precompiles shader assets to SPIR-V and omits Slang unless packaging is explicitly enabled.</summary>
    public bool? PrecompileShaders { get; init; }
    /// <summary>Optional local Slang distribution, supporting $(RuntimeIdentifier) for multi-target builds.</summary>
    public string? SlangDistributionDirectory { get; init; }
    public string[]? Nodes { get; init; }
    public ProjectBuildNodeManifest[]? NodeGraph { get; init; }
    public string? GameName { get; init; }
    public string? WindowTitle { get; init; }
    public int? WindowWidth { get; init; }
    public int? WindowHeight { get; init; }
    public string? AssetDirectory { get; init; }
    public string? RootAssetBundleName { get; init; }
    public string? AssemblyBundleName { get; init; }
    public string? BootloaderName { get; init; }
    public string? BootstrapAssemblyName { get; init; }
    public string[]? ExcludedAssemblyNames { get; init; }
    public AssetPackingRuleManifest[]? AssetPackingRules { get; init; }
    public bool? PackAssets { get; init; }
    public bool? BundleAssemblies { get; init; }
    public bool? BuildBootloader { get; init; }
    public bool? UseHostFxrBootloader { get; init; }
    public bool? EncryptAssemblyBundle { get; init; }
    public bool? ObfuscateManagedBootstrap { get; init; }
    public string? ManagedBootstrapObfuscatorCommand { get; init; }
    public bool? UseForgeRuntime { get; init; }
    public string? BifrostNativeLibraryPath { get; init; }
}
