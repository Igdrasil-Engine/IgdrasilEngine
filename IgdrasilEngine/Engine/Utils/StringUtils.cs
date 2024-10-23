namespace IgdrasilEngine.Engine.Utils;

public static class StringUtils
{
    public static string Format(this string format, IDictionary<string, string> values, StringComparison comparisonType = StringComparison.Ordinal)
    {
        return values.Aggregate(format, (current, p) => 
            current.Replace("{" + p.Key + "}", p.Value, comparisonType));
    }
}