using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.Graphics.Structures.Shaders;

[Serializable]
public class ShaderBindingDefinition : IEquatable<ShaderBindingDefinition>
{
    [SerializableField] public ShaderBindingSourceKind SourceKind { get; private set; }
    [SerializableField] public string SourceName { get; private set; }
    [SerializableField] public string TargetName { get; private set; }
    [SerializableField] public bool Transpose { get; private set; }

    private ShaderBindingDefinition()
    {
        SourceName = "";
        TargetName = "";
    }

    public ShaderBindingDefinition(ShaderBindingSourceKind sourceKind, string sourceName, string targetName, bool transpose = false)
    {
        SourceKind = sourceKind;
        SourceName = sourceName;
        TargetName = targetName;
        Transpose = transpose;
    }

    public bool Equals(ShaderBindingDefinition? other)
    {
        return other is not null
               && SourceKind == other.SourceKind
               && string.Equals(SourceName, other.SourceName, StringComparison.Ordinal)
               && string.Equals(TargetName, other.TargetName, StringComparison.Ordinal)
               && Transpose == other.Transpose;
    }

    public override bool Equals(object? obj) => obj is ShaderBindingDefinition other && Equals(other);

    public override int GetHashCode() => HashCode.Combine((int)SourceKind, SourceName, TargetName, Transpose);
}
