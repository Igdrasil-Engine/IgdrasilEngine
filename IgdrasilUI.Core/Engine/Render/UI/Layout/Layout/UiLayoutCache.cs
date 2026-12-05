using IgdrasilEngine.Engine.Render.UI.Documents;
using IgdrasilEngine.Engine.Render.UI.Runtime;

namespace IgdrasilEngine.Engine.Render.UI.Layout;

public sealed class UiLayoutCache(UiRuntime runtime)
{
    private readonly Dictionary<Element, UiRect> _boxes = [];

    public UiRect GetBox(Element element)
    {
        if (_boxes.TryGetValue(element, out var box) &&
            !runtime.Invalidation.IsDirty(element, UiDirtyFlags.Layout))
            return box;

        box = UiRect.Empty;
        _boxes[element] = box;
        runtime.Invalidation.Clear(element, UiDirtyFlags.Layout);
        return box;
    }

    public void SetBox(Element element, UiRect box)
    {
        _boxes[element] = box;
        runtime.Invalidation.Clear(element, UiDirtyFlags.Layout);
    }

    public void Invalidate(Element element) => _boxes.Remove(element);

    public void Clear() => _boxes.Clear();
}
