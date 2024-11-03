using IgdrasilEngine.Engine.UI.DocmentSystem.Attributes;
using IgdrasilEngine.Engine.UI.DocmentSystem.Processing;

namespace IgdrasilEngine.Engine.UI.DocmentSystem.Style.Requests;

[StyleRequest("import")]
public class ImportRequest : StyleRequest
{
    public override void Apply(UIElement element, IDictionary<string, string> variables) => 
        StyleSheet.Deserialize(TextProcessor.Execute(Content, variables));
}