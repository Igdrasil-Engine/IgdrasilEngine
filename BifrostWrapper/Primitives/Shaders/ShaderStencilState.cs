using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Bifrost.Enums;

namespace IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

/// <summary>Serializable stencil operations and masks for one polygon face.</summary>
public sealed record ShaderStencilState
{
    /// <summary>Operation when stencil comparison fails.</summary>
    [SerializableField] public StencilOperation Fail { get; init; } = StencilOperation.Keep;
    /// <summary>Operation when depth and stencil tests pass.</summary>
    [SerializableField] public StencilOperation Pass { get; init; } = StencilOperation.Keep;
    /// <summary>Operation when stencil passes but depth fails.</summary>
    [SerializableField] public StencilOperation DepthFail { get; init; } = StencilOperation.Keep;
    /// <summary>Comparison between masked reference and stored stencil value.</summary>
    [SerializableField] public CompareOperation Compare { get; init; } = CompareOperation.Always;
    /// <summary>Bits participating in comparison.</summary>
    [SerializableField] public uint ReadMask { get; init; } = uint.MaxValue;
    /// <summary>Bits that operations may modify.</summary>
    [SerializableField] public uint WriteMask { get; init; } = uint.MaxValue;
    /// <summary>Reference used by comparisons and Replace.</summary>
    [SerializableField] public uint Reference { get; init; }
}
