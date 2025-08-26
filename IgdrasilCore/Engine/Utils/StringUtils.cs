using System.Text.RegularExpressions;

namespace IgdrasilEngine.Engine.Utils;

public static partial class StringUtils
{
    public static string Format(this string format, IDictionary<string, string> values, StringComparison comparisonType = StringComparison.Ordinal)
    {
        return values.Aggregate(format, (current, p) => 
            current.Replace("{" + p.Key + "}", p.Value, comparisonType));
    }
    
    public static string SplitCamelCase(this string value, bool uppercase = true, string separator = " ")
    {
        var words = CamelCaseRegex().Matches(value).OfType<Match>()
            .Select(m =>
            {
                var value = m.Value;
                if (value.StartsWith('_')) value = value[1..];
                else if (value.StartsWith("m_")) value = value[2..];
                
                if (char.IsUpper(value[0]) ^ uppercase)
                {
                    if (uppercase)
                        return char.ToUpper(value[0]) + value[1..];
                    return char.ToLower(value[0]) + value[1..];
                }
                return value;
            })
            .ToArray();
        return string.Join(separator, words);
    }
    
    public static int ComputeFirstDifferenceIndex(this string str, string other)
    {
        ArgumentNullException.ThrowIfNull(str);
        ArgumentNullException.ThrowIfNull(other);

        var minLength = Math.Min(str.Length, other.Length);
        for (var i = 0; i < minLength; i++)
            if (str[i] != other[i]) 
                return i;
        return str.Length == other.Length ? -1 : minLength;
    }
    
    [GeneratedRegex("([A-Z]+(?![a-z])|[A-Z][a-z]+|[0-9]+|[a-z]+)")]
    private static partial Regex CamelCaseRegex();
}