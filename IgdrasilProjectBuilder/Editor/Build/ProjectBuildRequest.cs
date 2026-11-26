namespace IgdrasilEngine.Editor.Build;

public sealed class ProjectBuildRequest
{
    public required string TargetProjectPath { get; init; }
    public required string ProjectRoot { get; init; }
    public required string StagingDirectory { get; init; }
    public required string DistributionDirectory { get; init; }
    public string? BuildManifestPath { get; init; }

    public string Configuration { get; init; } = "Release";
    public bool PackAssets { get; init; }
    public bool BundleAssemblies { get; init; } = true;
    public bool BuildBootloader { get; init; } = true;
    public bool UseHostFxrBootloader { get; init; }
    public bool EncryptAssemblyBundle { get; init; } = true;
    public bool ObfuscateManagedBootstrap { get; init; }
    public string AssemblyBundleName { get; init; } = "assemblies.pack";
    public string BootloaderName { get; init; } = "IgdrasilBootloader";
    public string BootstrapAssemblyName { get; init; } = "IgdrasilManagedBootstrap";
    public string GameName { get; init; } = string.Empty;
    public string WindowTitle { get; init; } = string.Empty;
    public int? WindowWidth { get; init; }
    public int? WindowHeight { get; init; }
    public string RootAssetBundleName { get; init; } = "root.bin";
    public string? AssetDirectory { get; init; }
    public AssetPackingRuleManifest[] AssetPackingRules { get; init; } = [];
    public string? ManagedBootstrapObfuscatorCommand { get; init; }
    public string? BundleSecret { get; init; }
    public string? NativeBootloaderProjectDirectory { get; init; }
    /// <summary>Builds and packages the Forge runtime; set false only for an explicit legacy project.</summary>
    public bool UseForgeRuntime { get; init; } = true;
    /// <summary>Optional absolute path to the Bifrost native DLL. The default is the matching engine build output.</summary>
    public string? BifrostNativeLibraryPath { get; init; }
    public string[] ExcludedAssemblyNames { get; init; } = ["IgdrasilCore"];
}
