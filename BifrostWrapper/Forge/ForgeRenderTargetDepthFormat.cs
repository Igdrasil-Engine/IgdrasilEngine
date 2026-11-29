namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Depth/stencil attachment format.</summary>
public enum ForgeRenderTargetDepthFormat
{
    /// <summary>No depth/stencil attachment.</summary>
    None,
    /// <summary>32-bit floating-point depth without stencil.</summary>
    Depth32Float,
    /// <summary>24-bit normalized depth and 8-bit stencil.</summary>
    Depth24Stencil8,
    /// <summary>32-bit floating-point depth and 8-bit stencil.</summary>
    Depth32FloatStencil8
}
