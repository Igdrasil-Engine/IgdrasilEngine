using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Windows.Data;
using Wpf.Ui.Controls;

namespace IgdrasilEditorLite.Helpers;

public class ReplacementConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        JsonNode? node;
        if (parameter is string json) node = JsonNode.Parse(json);
        else node = parameter as JsonNode;
        var name = System.Convert.ToString(value, culture);
        if (node == null || name == null) return null;

        var jsonNode = node[name];
        if (jsonNode == null) return null;
        switch (jsonNode.GetValueKind())
        {
            case JsonValueKind.String:
            {
                var str = jsonNode.GetValue<string>();
                return typeof(Enum).IsAssignableFrom(targetType)
                    ? Enum.Parse(targetType, System.Convert.ToString(str, culture))
                    : System.Convert.ChangeType(str, targetType, culture);
            }
            case JsonValueKind.Number:
            {
                var num = jsonNode.GetValue<double>();
                return typeof(Enum).IsAssignableFrom(targetType)
                    ? Enum.GetValues(targetType).GetValue((int)num)
                    : System.Convert.ChangeType(num, targetType, culture);
            }
            case JsonValueKind.True:
                return System.Convert.ChangeType(true, targetType, culture);
            case JsonValueKind.False:
                return System.Convert.ChangeType(false, targetType, culture);
            case JsonValueKind.Undefined:
            case JsonValueKind.Object:
            case JsonValueKind.Array:
            case JsonValueKind.Null:
            default:
                return jsonNode.Deserialize(targetType);
        }
       
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}