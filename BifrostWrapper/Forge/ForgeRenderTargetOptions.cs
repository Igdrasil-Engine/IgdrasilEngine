namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Immutable dimensions and attachment formats for a render target.</summary>
/// <param name="Width">Positive width in pixels.</param>
/// <param name="Height">Positive height in pixels.</param>
public sealed record ForgeRenderTargetOptions(uint Width, uint Height)
{
    /// <summary>Color attachment format; None creates a depth-only target.</summary>
    public ForgeRenderTargetColorFormat ColorFormat { get; init; } = ForgeRenderTargetColorFormat.Rgba8;
    /// <summary>Depth/stencil attachment format.</summary>
    public ForgeRenderTargetDepthFormat DepthFormat { get; init; } = ForgeRenderTargetDepthFormat.Depth32FloatStencil8;

    /// <summary>Validates dimensions and format selection.</summary>
    public void Validate()
    {
        if (Width == 0 || Height == 0) throw new ArgumentOutOfRangeException(nameof(Width));
        if (!Enum.IsDefined(ColorFormat) || !Enum.IsDefined(DepthFormat)) throw new ArgumentOutOfRangeException(nameof(ColorFormat));
        if (ColorFormat == ForgeRenderTargetColorFormat.None && DepthFormat == ForgeRenderTargetDepthFormat.None)
            throw new ArgumentException("A render target needs at least one attachment.");
    }
}
