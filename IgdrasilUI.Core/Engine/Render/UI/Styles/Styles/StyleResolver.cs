using IgdrasilEngine.Engine.Render.UI.Documents;
using IgdrasilEngine.Engine.Render.UI.Runtime;

namespace IgdrasilEngine.Engine.Render.UI.Styles;

public sealed class StyleResolver(UiRuntime runtime)
{
    public ComputedStyle Resolve(Element element)
    {
        var style = Style.Empty
            .Merge(runtime.DefaultStyleSheet.GetMatchedStyle(element))
            .Merge(runtime.StyleSheet.GetMatchedStyle(element))
            .Merge(element.StyleObject);

        return new ComputedStyle(style.Values, runtime.StyleSheet.Version);
    }
}
