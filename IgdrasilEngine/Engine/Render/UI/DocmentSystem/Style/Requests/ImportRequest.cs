using IgdrasilEngine.Engine.Render.UI.DocmentSystem.Attributes;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem.Processing;

namespace IgdrasilEngine.Engine.Render.UI.DocmentSystem.Style.Requests;

[StyleRequest("import")]
public class ImportRequest : StyleRequest
{
    public override void Apply(UIElement element, IDictionary<string, string> variables) => 
        StyleSheet.Deserialize(TextProcessor.Execute(Content, variables));
}