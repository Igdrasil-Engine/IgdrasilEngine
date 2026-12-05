using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Fixed pipeline state for a Forge material.</summary>
public sealed record ForgeMaterialOptions : ShaderRenderState
{
    /// <summary>Uses premultiplied-alpha source-over blending, intended for UI and glyph atlases.</summary>
    public bool PremultipliedAlphaBlend { get; init; }

    /// <summary>Builds the binding-1 vertex layout required for instanced draws.</summary>
    public bool Instanced { get; init; }

    /// <summary>Copies the render state declared by a Rune pass into material options.</summary>
    /// <param name="state">Pass state.</param>
    /// <returns>Options preserving all pass depth/stencil settings.</returns>
    public static ForgeMaterialOptions FromRenderState(ShaderRenderState state)
    {
        ArgumentNullException.ThrowIfNull(state); state.Validate();
        return new ForgeMaterialOptions
        {
            DepthTest = state.DepthTest, DepthWrite = state.DepthWrite, DepthCompare = state.DepthCompare,
            StencilTest = state.StencilTest, StencilFront = state.StencilFront, StencilBack = state.StencilBack,
            DepthBoundsTest = state.DepthBoundsTest, MinDepthBounds = state.MinDepthBounds, MaxDepthBounds = state.MaxDepthBounds,
            UsesDepthTexture = state.UsesDepthTexture, ColorAttachmentCount = state.ColorAttachmentCount, Samples = state.Samples
        };
    }
}
