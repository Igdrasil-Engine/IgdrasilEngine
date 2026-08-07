using Silk.NET.OpenGL;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Editor.Tools;

public sealed class AssetImportContext
{
    public required string SourcePath { get; init; }
    public required YamlMappingNode Properties { get; init; }
    public required string AssetType { get; init; }
    public required bool CompileShaders { get; init; }
    public required bool PackCode { get; init; }
    public required string CurrentName { get; init; }
    public GL? GraphicsApi { get; init; }
}
