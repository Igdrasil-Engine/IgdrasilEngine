using System.Reflection;
using System.Text.RegularExpressions;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.UI.DocmentSystem.Attributes;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.UI.DocmentSystem.Style;

public abstract partial class StyleRequest
{
    
    private static readonly IDictionary<string, Type> Requests;
    
    static StyleRequest()
    {
        Requests = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => typeof(StyleRequest).IsAssignableFrom(type) 
                           && !type.IsAbstract 
                           && Attribute.IsDefined(type, typeof(StyleRequestAttribute)))
            .ToDictionary(type => type.GetCustomAttribute<StyleRequestAttribute>()!.Name);
    }
    
    [SerializableField] 
    public string Content = "";

    public abstract void Apply(UIElement element, IDictionary<string, string> variables);
    
    public static StyleRequest? Deserialize(string request)
    {
        var extractor = ContentExtractionRegex().Match(request);
        if (!extractor.Success) return null;
        var name = extractor.Groups["name"].Value;
        if (Requests[name].CreateInstance() is not StyleRequest req) return null;
        req.Content = extractor.Groups["content"].Value;
        return req;
    }
    public static string Serialize(StyleRequest request)
    {
        var attribute = request.GetType().GetCustomAttribute<StyleRequestAttribute>()!;
        return $"@{attribute.Name} {request.Content};\n";
    }
    
    [GeneratedRegex("@(?'name'[^ ]*)[ ]+(?'content'[^;]*);")]
    private static partial Regex ContentExtractionRegex();
}