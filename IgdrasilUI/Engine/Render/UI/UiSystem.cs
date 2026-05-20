using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Render.UI.Components;
using IgdrasilEngine.Engine.Render.UI.Parsing;
using IgdrasilEngine.Engine.Render.UI.Systems;
using IgdrasilEngine.Engine.SceneManagement;

namespace IgdrasilEngine.Engine.Render.UI;

public static class UiSystem
{
    public static void Initialize(Collection collection)
    {
        if (!collection.Systems.OfType<UiRuntimeSystem>().Any())
            collection.Systems.Add(new UiRuntimeSystem());
        if (!collection.Systems.OfType<UiRenderSystem>().Any())
            collection.Systems.Add(new UiRenderSystem());
    }

    public static Entity CreateEntity(string markup, string? css = null, string name = "UI")
    {
        var component = new UiDocumentComponent();
        component.LoadMarkup(markup);
        if (!string.IsNullOrWhiteSpace(css))
            component.LoadStyleSheet(css);

        var entity = new Entity { Name = name };
        entity.AddComponent(component);
        entity.AddComponent(new UiRenderComponent());
        return entity;
    }

    public static UiDocumentComponent CreateComponent(string markup, string? css = null)
    {
        var component = new UiDocumentComponent();
        component.LoadMarkup(markup);
        if (!string.IsNullOrWhiteSpace(css))
            component.LoadStyleSheet(css);
        return component;
    }

    public static Documents.Document ParseDocument(string markup) => UiHtmlParser.ParseDocument(markup);
}
