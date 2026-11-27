namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Fixed pipeline state for a Forge material.</summary>
public sealed record ForgeMaterialOptions
{
    /// <summary>Whether fragments participate in depth testing. Defaults to <see langword="true"/>.</summary>
    public bool DepthTest { get; init; } = true;

    /// <summary>Whether visible fragments write depth. Defaults to <see langword="true"/>.</summary>
    public bool DepthWrite { get; init; } = true;

    /// <summary>Uses premultiplied-alpha source-over blending, intended for UI and glyph atlases.</summary>
    public bool PremultipliedAlphaBlend { get; init; }

    /// <summary>Builds the binding-1 instance vertex layout required by <see cref="ForgeFrame.DrawInstanced"/>.</summary>
    public bool Instanced { get; init; }
}
