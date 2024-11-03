using System.Globalization;
using System.Windows.Data;

namespace IgdrasilAssetBundleEditor.Helpers.Converters;

public class JoinConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture) =>
        System.Convert.ChangeType(string.Join(parameter as string, 
            values.Select(obj => System.Convert.ToString(obj, culture))), targetType, culture);

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        return ((string)value).Split(parameter as string).Select((s, i) => System.Convert.ChangeType(s, targetTypes[i], culture)).ToArray();
    }
}