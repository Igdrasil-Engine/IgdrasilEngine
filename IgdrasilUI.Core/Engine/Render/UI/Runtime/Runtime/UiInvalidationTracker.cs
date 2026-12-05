using IgdrasilEngine.Engine.Render.UI.Documents;

namespace IgdrasilEngine.Engine.Render.UI.Runtime;

public sealed class UiInvalidationTracker
{
    private readonly Dictionary<Element, UiDirtyFlags> _dirty = [];

    public IEnumerable<Element> DirtyElements => _dirty.Keys;

    public void Mark(Element element, UiDirtyFlags flags, bool bubble = true)
    {
        if (flags == UiDirtyFlags.None) return;

        _dirty[element] = Get(element) | flags;

        if (!bubble) return;
        for (var parent = element.Parent; parent != null; parent = parent.Parent)
            _dirty[parent] = Get(parent) | Propagate(flags);
    }

    public UiDirtyFlags Get(Element element) =>
        _dirty.GetValueOrDefault(element, UiDirtyFlags.None);

    public bool IsDirty(Element element, UiDirtyFlags flags) =>
        (Get(element) & flags) != 0;

    public void Clear(Element element, UiDirtyFlags flags)
    {
        if (!_dirty.TryGetValue(element, out var current)) return;

        current &= ~flags;
        if (current == UiDirtyFlags.None)
            _dirty.Remove(element);
        else
            _dirty[element] = current;
    }

    public void ClearAll(Element element) => _dirty.Remove(element);

    public void Reset() => _dirty.Clear();

    private static UiDirtyFlags Propagate(UiDirtyFlags flags)
    {
        var result = UiDirtyFlags.None;
        if ((flags & UiDirtyFlags.Structure) != 0) result |= UiDirtyFlags.Structure | UiDirtyFlags.Layout | UiDirtyFlags.Paint | UiDirtyFlags.HitTest;
        if ((flags & UiDirtyFlags.Layout) != 0) result |= UiDirtyFlags.Layout | UiDirtyFlags.Paint | UiDirtyFlags.HitTest;
        if ((flags & UiDirtyFlags.Paint) != 0) result |= UiDirtyFlags.Paint;
        if ((flags & UiDirtyFlags.HitTest) != 0) result |= UiDirtyFlags.HitTest;
        return result;
    }
}
