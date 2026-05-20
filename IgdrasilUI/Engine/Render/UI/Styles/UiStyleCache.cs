using IgdrasilEngine.Engine.Render.UI.Documents;
using IgdrasilEngine.Engine.Render.UI.Runtime;

namespace IgdrasilEngine.Engine.Render.UI.Styles;

public sealed class UiStyleCache
{
    private readonly UiRuntime _runtime;
    private readonly StyleResolver _resolver;
    private readonly Dictionary<Element, ComputedStyle> _computed = [];

    public UiStyleCache(UiRuntime runtime)
    {
        _runtime = runtime;
        _resolver = new StyleResolver(runtime);
    }

    public ComputedStyle Get(Element element)
    {
        if (_computed.TryGetValue(element, out var style) &&
            style.StyleSheetVersion == _runtime.StyleSheet.Version &&
            !_runtime.Invalidation.IsDirty(element, UiDirtyFlags.Style))
            return style;

        style = _resolver.Resolve(element);
        _computed[element] = style;
        _runtime.Invalidation.Clear(element, UiDirtyFlags.Style);
        return style;
    }

    public void Invalidate(Element element) => _computed.Remove(element);

    public void Clear() => _computed.Clear();
}
