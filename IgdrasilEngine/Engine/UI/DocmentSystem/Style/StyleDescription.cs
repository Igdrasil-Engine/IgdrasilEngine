using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.UI.DocmentSystem.Attributes;
using IgdrasilEngine.Engine.UI.DocmentSystem.Processing;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.UI.DocmentSystem.Style;

public partial class StyleDescription
{
    [SerializableField] private readonly FilterType _type;
    [SerializableField] private readonly string _filter;
    [SerializableField] private readonly IDictionary<string, string> _properties;
    
    public StyleDescription(FilterType type, string filter, IDictionary<string, string> properties)
    {
        _type = type;
        _filter = filter;
        _properties = properties;
    }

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
    public void Apply(UIElement element, IDictionary<string, string> variables)
    {
        var type = element.GetType();
        foreach (var info in type.GetFields(MemberType.AllInstance))
        {
            var attribute = info.GetCustomAttribute<StylePropertyAttribute>();
            if (attribute != null && _properties.TryGetValue(attribute.Name ?? info.Name.SplitCamelCase("-"), out var value))
                info.SetValue(element, Convert.ChangeType(TextProcessor.Execute(value, variables), info.FieldType));
        }

        foreach (var info in type.GetProperties(MemberType.AllInstance))
        {
            var attribute = info.GetCustomAttribute<StylePropertyAttribute>();
            if (attribute != null && _properties.TryGetValue(attribute.Name ?? info.Name.SplitCamelCase("-"), out var value))
                info.SetValue(element, Convert.ChangeType(TextProcessor.Execute(value, variables), info.PropertyType));
        }
    }

    public bool TryApply(UIElement element, IDictionary<string, string> variables)
    {
        if (!CanApply(element)) return false;
        Apply(element, variables);
        return true;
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
        var properties = PropertyRegex().Matches(content).Where(x => x.Success);
        return new StyleDescription(type, name, properties.ToDictionary(
            x => x.Groups["key"].Value, 
            x => x.Groups["value"].Value));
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
        foreach (var (key, value) in description._properties)
            builder.AppendLine($"\t{key}: {value};");
        builder.AppendLine("}");
        
        return builder.ToString();
    }
    
    [GeneratedRegex(@"(?'key'[^\s\/*\n]{1}[^:\/]*):[\s]*(?'value'[^;]*);")]
    private static partial Regex PropertyRegex();
    
    [GeneratedRegex(@"(?'name'[^{\s]*)[\s]*{(?'content'[^}]*)}")]
    private static partial Regex ContentExtractionRegex();

    public enum FilterType
    {
        Id,
        Class,
        Element
    }
}