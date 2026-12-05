using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Bifrost.Primitives.Image;

namespace IgdrasilEngine.Engine.Integrations;

public static class RawImageSupport
{
    public static ForgeTexture ToForge(this RawImage image) => 
        Igdrasil.Graphics.CreateTexture(image.Width, image.Height, image.Data);
}