using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Bifrost.Enums;

namespace IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

/// <summary>Serializable depth/stencil state associated with a Rune pass.</summary>
public record ShaderRenderState
{
    /// <summary>Whether fragments participate in depth testing.</summary>
    [SerializableField] public bool DepthTest { get; init; } = true;
    /// <summary>Whether passing fragments write depth.</summary>
    [SerializableField] public bool DepthWrite { get; init; } = true;
    /// <summary>Depth comparison, including Greater/GreaterOrEqual for reversed depth.</summary>
    [SerializableField] public CompareOperation DepthCompare { get; init; } = CompareOperation.Less;
    /// <summary>Enables stencil tests and operations.</summary>
    [SerializableField] public bool StencilTest { get; init; }
    /// <summary>Front-facing stencil configuration.</summary>
    [SerializableField] public ShaderStencilState StencilFront { get; init; } = new();
    /// <summary>Back-facing stencil configuration.</summary>
    [SerializableField] public ShaderStencilState StencilBack { get; init; } = new();
    /// <summary>Requires the optional device depthBounds feature when enabled.</summary>
    [SerializableField] public bool DepthBoundsTest { get; init; }
    /// <summary>Lower allowed depth bound.</summary>
    [SerializableField] public float MinDepthBounds { get; init; }
    /// <summary>Upper allowed depth bound.</summary>
    [SerializableField] public float MaxDepthBounds { get; init; } = 1;
    /// <summary>Requires a depth texture at set 0, binding 2.</summary>
    [SerializableField] public bool UsesDepthTexture { get; init; }

    /// <summary>Rejects invalid enum values and depth bounds before creating native state.</summary>
    public void Validate()
    {
        if (!Enum.IsDefined(DepthCompare)) throw new ArgumentOutOfRangeException(nameof(DepthCompare));
        if (!float.IsFinite(MinDepthBounds) || !float.IsFinite(MaxDepthBounds) || MinDepthBounds < 0 || MaxDepthBounds > 1 || MinDepthBounds > MaxDepthBounds)
            throw new ArgumentOutOfRangeException(nameof(MinDepthBounds), "Depth bounds must satisfy 0 <= min <= max <= 1.");
        foreach (var face in new[] { StencilFront, StencilBack })
        {
            ArgumentNullException.ThrowIfNull(face);
            if (!Enum.IsDefined(face.Compare) || !Enum.IsDefined(face.Fail) || !Enum.IsDefined(face.Pass) || !Enum.IsDefined(face.DepthFail))
                throw new ArgumentOutOfRangeException(nameof(StencilFront), "Invalid stencil operation or comparison.");
        }
    }
}
