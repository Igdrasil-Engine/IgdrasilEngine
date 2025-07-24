using System.Text;
using System.Text.RegularExpressions;
using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Style;

public partial class StyleSheet
{
    [SerializableField] private readonly List<StyleRequest> _requests = [];
    [SerializableField] private readonly List<StyleDescription> _descriptions = [];
    
    public void AddRequest(StyleRequest request) => _requests.Add(request);
    public void AddDescription(StyleDescription description) => _descriptions.Add(description);
    
    public void RemoveRequest(StyleRequest request) => _requests.Remove(request);
    public void RemoveDescription(StyleDescription description) => _descriptions.Remove(description);

    public void Apply(UIDocument document)
    {
        var sheet = new StyleSheet();
        sheet._requests.AddRange(_requests);
        sheet._descriptions.AddRange(_descriptions);
        
        var dictionary = new Dictionary<string, string>();
        foreach (var request in _requests)
            request.Apply(sheet, dictionary);
        
        Apply(document, dictionary);
    }

    private void Apply(UIElement element, Dictionary<string, string> variables)
    {
        element.ApplyStyles(_descriptions
            .Where(description => description.CanApply(element))
            .OrderByDescending(description => description.Filter)
            .Select(description => description.Properties),
            variables
        );
        element.Children.ForEach(e => Apply(e, variables));
    }

    public static StyleSheet Deserialize(string content)
    {
        var sheet = new StyleSheet();

        var matches = FormatRegex().Matches(content);
        foreach (Match match in matches)
            if (match.Groups["request"].Success)
            {
                if (StyleRequest.Deserialize(match.Groups["request"].Value) is { } request) 
                    sheet._requests.Add(request);
            }
            else if (match.Groups["class"].Success)
            {
                if (StyleDescription.Deserialize(match.Groups["class"].Value) is { } description) 
                    sheet._descriptions.Add(description);
            }
            else if (match.Groups["id"].Success)
            {
                if (StyleDescription.Deserialize(match.Groups["id"].Value) is { } description) 
                    sheet._descriptions.Add(description);
            }
            else if (match.Groups["element"].Success)
            {
                if (StyleDescription.Deserialize(match.Groups["element"].Value) is { } description) 
                    sheet._descriptions.Add(description);
            }
        
        return sheet;
    }
    public static string Serialize(StyleSheet sheet)
    {
        var str = new StringBuilder();
        foreach (var request in sheet._requests)
            str.AppendLine(StyleRequest.Serialize(request));
        foreach (var request in sheet._descriptions)
            str.AppendLine(StyleDescription.Serialize(request));
        return str.ToString();
    }

    [GeneratedRegex(@"(?'request'@[^;{}]*;)*(?'class'[.]{1}[^}]*})*(?'id'[#]{1}[^}]*})*(?'element'[^@#.\n}\/^{]*{[^}]*})*(?'comment'\/\*[^\/\*]*\*\/)*\n*")]
    private static partial Regex FormatRegex();
}