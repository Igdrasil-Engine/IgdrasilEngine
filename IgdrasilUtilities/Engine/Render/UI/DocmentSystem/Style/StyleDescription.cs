using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem.Attributes;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem.Processing;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.Render.UI.DocmentSystem.Style;

public partial class StyleDescription(StyleDescription.FilterType type, string filter, StyleProperties properties)
{
    [SerializableField] private readonly FilterType _type = type;
    [SerializableField] private readonly string _filter = filter;
    [SerializableField] private readonly StyleProperties _properties = properties;
    
    public FilterType Type => _type;
    public string Filter => _filter;
    public StyleProperties Properties => _properties;
    
    internal StyleDescription() : this(FilterType.Class, "", new StyleProperties()) {}

    public bool CanApply(UIElement element)
    {
        return _type switch
        {
            FilterType.Id => element.Id == _filter,
            FilterType.Class => element.Class == _filter,
            FilterType.Element => element.ElementName == _filter,
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    

    public static StyleDescription? Deserialize(string description)
    {
        var extractor = ContentExtractionRegex().Match(description);
        if (!extractor.Success) return null;
        
        var name = extractor.Groups["name"].Value;
        FilterType type;
        switch (name[0])
        {
            case '.':
                type = FilterType.Class;
                name = name[1..];
                break;
            case '#':
                type = FilterType.Id;
                name = name[1..];
                break;
            default:
                type = FilterType.Element;
                break;
        }
        var content = extractor.Groups["content"].Value;
        return new StyleDescription(type, name, StyleProperties.Deserialize(content));
    }
    public static string Serialize(StyleDescription description)
    {
        var builder = new StringBuilder();
        
        builder.Append(description._type switch
        {
            FilterType.Class => ".",
            FilterType.Id => "#",
            FilterType.Element => "",
            _ => throw new ArgumentOutOfRangeException()
        });
        builder.AppendLine($"{description._filter} {{");
        builder.AppendLine(StyleProperties.Serialize(description._properties));
        builder.AppendLine("}");
        
        return builder.ToString();
    }
    
    [GeneratedRegex(@"(?'name'[^{\s]*)[\s]*{(?'content'[^}]*)}")]
    private static partial Regex ContentExtractionRegex();

    public enum FilterType
    {
        Id,
        Class,
        Element
    }
}