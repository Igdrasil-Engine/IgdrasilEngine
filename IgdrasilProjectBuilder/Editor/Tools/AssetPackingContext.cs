using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Editor.Tools;

public sealed class AssetPackingContext
{
    public required Guid Guid { get; init; }
    public required string SourcePath { get; init; }
    public required string RelativePath { get; init; }
    public required string Name { get; init; }
    public required YamlMappingNode Properties { get; init; }
    public required object Asset { get; init; }
}
