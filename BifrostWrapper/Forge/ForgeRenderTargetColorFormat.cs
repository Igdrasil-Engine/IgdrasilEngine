namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Color attachment format of a Forge render target.</summary>
public enum ForgeRenderTargetColorFormat
{
    /// <summary>Depth-only target.</summary>
    None,
    /// <summary>Linear RGBA8.</summary>
    Rgba8,
    /// <summary>sRGB RGBA8.</summary>
    Rgba8Srgb,
    /// <summary>Four half-precision floating-point channels.</summary>
    Rgba16Float,
    /// <summary>Four full-precision floating-point channels.</summary>
    Rgba32Float,
    /// <summary>One exact unsigned 32-bit channel.</summary>
    R32Uint,
    /// <summary>Two exact unsigned 32-bit channels, suitable for object/material identity pairs.</summary>
    Rg32Uint,
    /// <summary>Four exact unsigned 32-bit channels.</summary>
    Rgba32Uint
}
