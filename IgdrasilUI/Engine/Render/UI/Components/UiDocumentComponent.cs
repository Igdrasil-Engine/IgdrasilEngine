using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Render.UI.Documents;
using IgdrasilEngine.Engine.Render.UI.Parsing;
using IgdrasilEngine.Engine.Render.UI.Runtime;

namespace IgdrasilEngine.Engine.Render.UI.Components;

public class UiDocumentComponent : Component
{
    public Document Document { get; private set; } = new() { TagName = "document" };

    public UiRuntime? Runtime { get; private set; }

    public bool AutoUpdate { get; set; } = true;

    public UiRuntime EnsureRuntime()
    {
        Runtime ??= new UiRuntime(Document);
        return Runtime;
    }

    public void SetDocument(Document document)
    {
        Document = document;
        Runtime = null;
        OnChange.Invoke(this);
    }

    public void LoadMarkup(string markup) => SetDocument(UiHtmlParser.ParseDocument(markup));

    public void LoadStyleSheet(string css, bool asDefault = false)
    {
        var runtime = EnsureRuntime();
        var target = asDefault ? runtime.DefaultStyleSheet : runtime.StyleSheet;
        var sheet = UiCssParser.ParseStyleSheet(css);

        foreach (var rule in sheet.Rules)
            target.AddRule(rule.Selector, rule.Style.Clone());

        OnChange.Invoke(this);
    }
}
