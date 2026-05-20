using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Render.UI.Rendering;

namespace IgdrasilEngine.Engine.Render.UI.Components;

public class UiRenderComponent : Component
{
    private UiRenderPass? _pass;

    public bool IsEnabled { get; set; } = true;

    public int RenderOrder { get; set; } = 10_000;

    public bool AutoUpdate { get; set; } = true;

    public bool PixelSnap { get; set; } = true;

    public IUiCommandRenderer Renderer { get; set; } = UiCommandRenderer.Immediate;

    public Font? DefaultFont { get; set; }

    public Dictionary<string, Font> Fonts { get; } = [];

    public void RegisterFont(Font font)
    {
        Fonts[font.Name] = font;
        DefaultFont ??= font;
    }

    public Font? ResolveFont(string? name)
    {
        if (!string.IsNullOrWhiteSpace(name) && Fonts.TryGetValue(name, out var font))
            return font;

        return DefaultFont;
    }

    internal UiRenderPass EnsurePass(UiDocumentComponent document)
    {
        _pass ??= new UiRenderPass(document, this);
        return _pass;
    }

    internal UiRenderPass? Pass => _pass;
}
