using System.Globalization;
using System.Windows.Data;

namespace IgdrasilAssetBundleEditor.Helpers.Converters;

public class FormatConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture) => 
        string.Format((string)parameter, values);

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        return ((string)value).Split(parameter as string).Select((s, i) => System.Convert.ChangeType(s, targetTypes[i], culture)).ToArray();
    }
}