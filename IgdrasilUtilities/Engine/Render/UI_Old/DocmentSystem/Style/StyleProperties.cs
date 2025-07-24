using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Attributes;
using IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Processing;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Style;

public partial class StyleProperties(IDictionary<string, string> properties)
{
    [SerializableField] private readonly IDictionary<string, string> _properties = properties;

    internal StyleProperties() : this(new Dictionary<string, string>()){}

    public void Apply(UIElement element, IDictionary<string, string> variables)
    {
        var type = element.GetType();
        foreach (var info in type.GetFields(MemberType.AllInstance))
        {
            var attribute = info.GetCustomAttribute<StylePropertyAttribute>();
            if (attribute != null && _properties.TryGetValue(attribute.Name ?? info.Name.SplitCamelCase(false, "-"), out var value))
                info.SetValue(element, Convert.ChangeType(TextProcessor.Execute(value, variables), info.FieldType));
        }

        foreach (var info in type.GetProperties(MemberType.AllInstance))
        {
            var attribute = info.GetCustomAttribute<StylePropertyAttribute>();
            if (attribute != null && _properties.TryGetValue(attribute.Name ?? info.Name.SplitCamelCase(false, "-"), out var value))
                info.SetValue(element, Convert.ChangeType(TextProcessor.Execute(value, variables), info.PropertyType));
        }
    }
    public static StyleProperties Deserialize(string content)
    {
        var properties = PropertyRegex().Matches(content).Where(x => x.Success);
        return new StyleProperties(properties.ToDictionary(
            x => x.Groups["key"].Value, 
            x => x.Groups["value"].Value));
    }
    public static string Serialize(StyleProperties description)
    {
        var builder = new StringBuilder();
        foreach (var (key, value) in description._properties)
            builder.AppendLine($"\t{key}: {value};");
        return builder.ToString();
    }
    
    [GeneratedRegex(@"(?'key'[^\s\/*\n]{1}[^:\/]*):[\s]*(?'value'[^;]*);")]
    private static partial Regex PropertyRegex();
}