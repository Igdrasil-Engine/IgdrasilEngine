using System.Text.Json;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Editor.Build;

public sealed class ProjectBuildManifestLoader
{
    private static readonly string[] SupportedManifestNames =
    [
        "igdrasil.build.json",
        "igdrasil.build.yaml",
        "igdrasil.build.yml"
    ];

    public string? ResolveManifestPath(ProjectBuildRequest request)
    {
        if (!string.IsNullOrWhiteSpace(request.BuildManifestPath))
            return Path.GetFullPath(request.BuildManifestPath);

        var projectDirectory = Path.GetDirectoryName(request.TargetProjectPath);
        if (string.IsNullOrWhiteSpace(projectDirectory))
            return null;

        foreach (var fileName in SupportedManifestNames)
        {
            var path = Path.Combine(projectDirectory, fileName);
            if (File.Exists(path))
                return path;
        }

        return null;
    }

    public ProjectBuildManifest? Load(string? path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            return null;

        var extension = Path.GetExtension(path);
        return extension.ToLowerInvariant() switch
        {
            ".json" => LoadJson(path),
            ".yaml" or ".yml" => LoadYaml(path),
            _ => throw new NotSupportedException($"Unsupported build manifest format '{extension}'.")
        };
    }

    private static ProjectBuildManifest LoadJson(string path)
    {
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<ProjectBuildManifest>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new ProjectBuildManifest();
    }

    private static ProjectBuildManifest LoadYaml(string path)
    {
        using var reader = new StreamReader(path);
        var yaml = new YamlStream();
        yaml.Load(reader);

        if (yaml.Documents.Count == 0 || yaml.Documents[0].RootNode is not YamlMappingNode root)
            return new ProjectBuildManifest();

        return new ProjectBuildManifest
        {
            Targets = GetTargets(root),
            WslDistribution = GetString(root, "wslDistribution"),
            SelfContained = GetBool(root, "selfContained"),
            BundlePocl = GetBool(root, "bundlePocl"),
            PoclDistributionDirectory = GetString(root, "poclDistributionDirectory"),
            BundleSlangCompiler = GetBool(root, "bundleSlangCompiler"),
            PrecompileShaders = GetBool(root, "precompileShaders"),
            SlangDistributionDirectory = GetString(root, "slangDistributionDirectory"),
            Nodes = GetStringSequence(root, "nodes"),
            NodeGraph = GetNodeGraph(root, "nodeGraph"),
            GameName = GetString(root, "gameName"),
            WindowTitle = GetString(root, "windowTitle"),
            WindowWidth = GetInt(root, "windowWidth"),
            WindowHeight = GetInt(root, "windowHeight"),
            AssetDirectory = GetString(root, "assetDirectory"),
            RootAssetBundleName = GetString(root, "rootAssetBundleName"),
            AssemblyBundleName = GetString(root, "assemblyBundleName"),
            BootloaderName = GetString(root, "bootloaderName"),
            BootstrapAssemblyName = GetString(root, "bootstrapAssemblyName"),
            ExcludedAssemblyNames = GetStringSequence(root, "excludedAssemblyNames"),
            AssetPackingRules = GetAssetPackingRules(root, "assetPackingRules"),
            PackAssets = GetBool(root, "packAssets"),
            BundleAssemblies = GetBool(root, "bundleAssemblies"),
            BuildBootloader = GetBool(root, "buildBootloader"),
            UseHostFxrBootloader = GetBool(root, "useHostFxrBootloader"),
            EncryptAssemblyBundle = GetBool(root, "encryptAssemblyBundle"),
            ObfuscateManagedBootstrap = GetBool(root, "obfuscateManagedBootstrap"),
            ManagedBootstrapObfuscatorCommand = GetString(root, "managedBootstrapObfuscatorCommand"),
            UseForgeRuntime = GetBool(root, "useForgeRuntime"),
            BifrostNativeLibraryPath = GetString(root, "bifrostNativeLibraryPath")
        };
    }

    private static string? GetString(YamlMappingNode root, string key)
    {
        return TryGetNode(root, key, out var node) && node is YamlScalarNode scalar
            ? scalar.Value
            : null;
    }

    private static string[]? GetTargets(YamlMappingNode root)
    {
        if (!TryGetNode(root, "targets", out var node)) return null;
        if (node is not YamlSequenceNode sequence)
            throw new FormatException("Build manifest targets must be a sequence of runtime identifiers.");
        return sequence.Children.Select(child => child is YamlScalarNode scalar && !string.IsNullOrWhiteSpace(scalar.Value)
            ? scalar.Value
            : throw new FormatException("Every build target must be a non-empty runtime identifier.")).ToArray();
    }

    private static bool? GetBool(YamlMappingNode root, string key)
    {
        if (!TryGetNode(root, key, out var node) || node is not YamlScalarNode scalar)
            return null;

        return bool.TryParse(scalar.Value, out var value) ? value : null;
    }

    private static int? GetInt(YamlMappingNode root, string key)
    {
        if (!TryGetNode(root, key, out var node) || node is not YamlScalarNode scalar)
            return null;

        return int.TryParse(scalar.Value, out var value) ? value : null;
    }

    private static string[]? GetStringSequence(YamlMappingNode root, string key)
    {
        if (!TryGetNode(root, key, out var node) || node is not YamlSequenceNode sequence)
            return null;

        return sequence.Children
            .OfType<YamlScalarNode>()
            .Select(item => item.Value)
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Cast<string>()
            .ToArray();
    }

    private static ProjectBuildNodeManifest[]? GetNodeGraph(YamlMappingNode root, string key)
    {
        if (!TryGetNode(root, key, out var node) || node is not YamlSequenceNode sequence)
            return null;

        var result = new List<ProjectBuildNodeManifest>();
        foreach (var child in sequence.Children)
        {
            switch (child)
            {
                case YamlScalarNode scalar when !string.IsNullOrWhiteSpace(scalar.Value):
                    result.Add(new ProjectBuildNodeManifest { Id = scalar.Value! });
                    break;
                case YamlMappingNode mapping:
                {
                    var id = GetString(mapping, "id");
                    if (string.IsNullOrWhiteSpace(id))
                        continue;

                    result.Add(new ProjectBuildNodeManifest
                    {
                        Id = id,
                        Enabled = GetBool(mapping, "enabled") ?? true,
                        DependsOn = GetStringSequence(mapping, "dependsOn")
                    });
                    break;
                }
            }
        }

        return result.Count > 0 ? result.ToArray() : null;
    }

    private static AssetPackingRuleManifest[]? GetAssetPackingRules(YamlMappingNode root, string key)
    {
        if (!TryGetNode(root, key, out var node) || node is not YamlSequenceNode sequence)
            return null;

        var result = new List<AssetPackingRuleManifest>();
        foreach (var child in sequence.Children.OfType<YamlMappingNode>())
        {
            var bundleName = GetString(child, "bundleName");
            if (string.IsNullOrWhiteSpace(bundleName))
                continue;

            result.Add(new AssetPackingRuleManifest
            {
                BundleName = bundleName,
                PathStartsWith = GetString(child, "pathStartsWith"),
                AssetType = GetString(child, "assetType"),
                Content = GetString(child, "content"),
                Extensions = GetStringSequence(child, "extensions"),
                Priority = GetInt(child, "priority") ?? 0
            });
        }

        return result.Count > 0 ? result.ToArray() : null;
    }

    private static bool TryGetNode(YamlMappingNode root, string key, out YamlNode? node)
    {
        foreach (var entry in root.Children)
        {
            if (entry.Key is YamlScalarNode scalar
                && string.Equals(scalar.Value, key, StringComparison.OrdinalIgnoreCase))
            {
                node = entry.Value;
                return true;
            }
        }

        node = null;
        return false;
    }
}
