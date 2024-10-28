using IgdrasilEngine.Engine.UI.DocmentSystem.Attributes;
using IgdrasilEngine.Engine.UI.DocmentSystem.Processing;

namespace IgdrasilEngine.Engine.UI.DocmentSystem.Style.Requests;

[StyleRequest("bind")]
public class BindingRequest : StyleRequest
{
    public override void Apply(UIElement element, IDictionary<string, string> variables)
    {
        var str = TextProcessor.Execute(Content, variables).Split(" ");
        if (str.Length != 2) throw new FormatException("Variable request format is invalid! Correct format: bind <key> <property>");
        variables[str[0]] = str[1]; // Как блять подключить метод???
    }
}