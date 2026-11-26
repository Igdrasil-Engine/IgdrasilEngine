using IgdrasilEngine.Engine.Bifrost.Forge;

namespace IgdrasilEngine.Engine.Render.UI.Forge;

/// <summary>Resolves a UI image source into a texture owned by the current Forge context.</summary>
public interface IForgeUiImageResolver
{
    /// <summary>Returns a premultiplied-alpha texture for a UI source, or <see langword="null"/> when it is unavailable.</summary>
    ForgeTexture? Resolve(string source);
}
