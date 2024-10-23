using System.Text.RegularExpressions;

namespace IgdrasilEngineEditorUtilities.Tools.Utils;

public static partial class StringUtils
{
    public static string SplitCamelCase(this string value)
    {
        var words = CamelCaseRegex().Matches(value).OfType<Match>()
            .Select(m =>
            {
                var value = m.Value;
                if (value.StartsWith('_')) value = value[1..];
                else if (value.StartsWith("m_")) value = value[2..];
                if (char.IsUpper(value[0])) return char.ToUpper(m.Value[0]) + m.Value[1..];
                return value;
            })
            .ToArray();
        return string.Join(" ", words);
    }
    
    [GeneratedRegex("([A-Z]+(?![a-z])|[A-Z][a-z]+|[0-9]+|[a-z]+)")]
    private static partial Regex CamelCaseRegex();
}