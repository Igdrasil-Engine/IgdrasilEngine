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
    /// <summary>Ordered color formats overriding ColorFormat; empty creates a depth-only target. Maximum eight, subject to device limits.</summary>
    public IReadOnlyList<ForgeRenderTargetColorFormat>? ColorFormats { get; init; }
    /// <summary>Samples per pixel: 1, 2, 4, 8, 16, 32 or 64, subject to GPU format support. Sampling/readback uses automatic single-sample resolves.</summary>
    public uint Samples { get; init; } = 1;
    /// <summary>Enables compute writes to linear, single-sample color attachments.</summary>
    public bool Storage { get; init; }

    internal ForgeRenderTargetColorFormat[] GetColorFormats() => ColorFormats?.ToArray()
        ?? (ColorFormat == ForgeRenderTargetColorFormat.None ? [] : [ColorFormat]);

    /// <summary>Validates dimensions and format selection.</summary>
    public void Validate()
    {
        if (Width == 0 || Height == 0) throw new ArgumentOutOfRangeException(nameof(Width));
        if (!Enum.IsDefined(ColorFormat) || !Enum.IsDefined(DepthFormat)) throw new ArgumentOutOfRangeException(nameof(ColorFormat));
        var colors = GetColorFormats();
        if (colors.Length > 8 || colors.Any(format => !Enum.IsDefined(format) || format == ForgeRenderTargetColorFormat.None))
            throw new ArgumentException("Color formats must contain at most eight valid, non-None attachments.", nameof(ColorFormats));
        if (Samples == 0 || Samples > 64 || (Samples & (Samples - 1)) != 0) throw new ArgumentOutOfRangeException(nameof(Samples));
        if (Storage && (Samples != 1 || colors.Length == 0 || colors.Contains(ForgeRenderTargetColorFormat.Rgba8Srgb)))
            throw new ArgumentException("Storage targets require linear, single-sample color attachments.",nameof(Storage));
        if (colors.Length == 0 && DepthFormat == ForgeRenderTargetDepthFormat.None)
            throw new ArgumentException("A render target needs at least one attachment.");
    }
}
