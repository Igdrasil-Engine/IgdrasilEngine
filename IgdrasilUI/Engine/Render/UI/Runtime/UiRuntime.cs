using IgdrasilEngine.Engine.Render.UI.Documents;
using IgdrasilEngine.Engine.Render.UI.Layout;
using IgdrasilEngine.Engine.Render.UI.Rendering;
using IgdrasilEngine.Engine.Render.UI.Styles;

namespace IgdrasilEngine.Engine.Render.UI.Runtime;

public sealed class UiRuntime
{
    public UiRuntime(Document document)
    {
        Document = document;
        Styles = new UiStyleCache(this);
        Layout = new UiLayoutCache(this);
        Render = new UiRenderCache(this);
        document.OnValueChange += OnDocumentValueChange;
        StyleSheet.Changed += _ => InvalidateStyleSheet();
        DefaultStyleSheet.Changed += _ => InvalidateStyleSheet();
        Invalidation.Mark(document, UiDirtyFlags.All, false);
    }

    public Document Document { get; }
    public StyleSheet StyleSheet { get; } = new();
    public StyleSheet DefaultStyleSheet { get; } = new();
    public UiInvalidationTracker Invalidation { get; } = new();
    public UiStyleCache Styles { get; }
    public UiLayoutCache Layout { get; }
    public UiRenderCache Render { get; }

    public void InvalidateStyleSheet()
    {
        foreach (var element in Document.Descendants(true))
            Invalidation.Mark(element, UiDirtyFlags.Style | UiDirtyFlags.Layout | UiDirtyFlags.Paint, false);
    }

    public void Update()
    {
        foreach (var element in Invalidation.DirtyElements.ToArray())
        {
            if (Invalidation.IsDirty(element, UiDirtyFlags.Style))
                Styles.Invalidate(element);
            if (Invalidation.IsDirty(element, UiDirtyFlags.Layout))
                Layout.Invalidate(element);
            if (Invalidation.IsDirty(element, UiDirtyFlags.Paint))
                Render.Invalidate(element);
        }
    }

    private void OnDocumentValueChange(Element source, string name, object? value, object? oldValue)
    {
        var flags = name switch
        {
            "id" or "class" or "tag" => UiDirtyFlags.Style | UiDirtyFlags.Layout | UiDirtyFlags.Paint | UiDirtyFlags.HitTest,
            "style" => UiDirtyFlags.Style | UiDirtyFlags.Layout | UiDirtyFlags.Paint,
            "state" => UiDirtyFlags.Style | UiDirtyFlags.Paint | UiDirtyFlags.HitTest,
            "text" => UiDirtyFlags.Layout | UiDirtyFlags.Paint,
            "source" => UiDirtyFlags.Layout | UiDirtyFlags.Paint,
            "alt" => UiDirtyFlags.Paint,
            "child" => UiDirtyFlags.Structure | UiDirtyFlags.Layout | UiDirtyFlags.Paint | UiDirtyFlags.HitTest,
            _ => UiDirtyFlags.Paint
        };

        Invalidation.Mark(source, flags);
    }
}
