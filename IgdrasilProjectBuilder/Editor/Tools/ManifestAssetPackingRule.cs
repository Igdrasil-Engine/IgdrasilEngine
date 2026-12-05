using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Editor.Tools;

public sealed class ManifestAssetPackingRule : IPackingRule
{
    private readonly string _bundleName;
    private readonly string? _pathStartsWith;
    private readonly string? _assetType;
    private readonly string? _content;
    private readonly HashSet<string>? _extensions;

    public ManifestAssetPackingRule(
        string bundleName,
        int priority = 0,
        string? pathStartsWith = null,
        string? assetType = null,
        string? content = null,
        IEnumerable<string>? extensions = null)
    {
        _bundleName = bundleName;
        _pathStartsWith = NormalizePath(pathStartsWith);
        _assetType = assetType;
        _content = content;
        _extensions = extensions?
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Select(NormalizeExtension)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        Priority = priority;
    }

    public int Priority { get; }

    public string PackTo(AssetPackingContext context, string prevRuleVariant, IReadOnlyCollection<string> pickedNames)
    {
        if (!Matches(context))
            return prevRuleVariant;

        return _bundleName;
    }

    private bool Matches(AssetPackingContext context)
    {
        if (!string.IsNullOrWhiteSpace(_pathStartsWith)
            && !NormalizePath(context.RelativePath).StartsWith(_pathStartsWith, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(_assetType)
            && !MatchesScalar(context.Properties, "Type", _assetType))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(_content)
            && !MatchesScalar(context.Properties, "Content", _content))
        {
            return false;
        }

        if (_extensions is not null && _extensions.Count > 0)
        {
            var extension = NormalizeExtension(Path.GetExtension(context.SourcePath));
            if (!_extensions.Contains(extension))
                return false;
        }

        return true;
    }

    private static bool MatchesScalar(YamlMappingNode properties, string key, string expected)
    {
        return properties.Children.TryGetValue(new YamlScalarNode(key), out var value)
               && value is YamlScalarNode scalar
               && string.Equals(scalar.Value, expected, StringComparison.OrdinalIgnoreCase);
    }

    private static string NormalizePath(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        return value
            .Replace('\\', '/')
            .TrimStart('/')
            .TrimEnd('/');
    }

    private static string NormalizeExtension(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        return value.StartsWith(".", StringComparison.Ordinal)
            ? value
            : $".{value}";
    }
}
