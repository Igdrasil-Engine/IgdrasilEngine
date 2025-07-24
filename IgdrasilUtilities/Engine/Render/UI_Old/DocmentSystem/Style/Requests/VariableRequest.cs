using IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Attributes;
using IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Processing;

namespace IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Style.Requests;

[StyleRequest("var")]
public class VariableRequest : StyleRequest
{
    public override void Apply(StyleSheet sheet, IDictionary<string, string> variables)
    { 
        var str = TextProcessor.Execute(Content, variables).Split(" ");
        if (str.Length != 2) throw new FormatException("Variable request format is invalid! Correct format: var <key> <value>");
        variables[str[0]] = str[1];
    }
}