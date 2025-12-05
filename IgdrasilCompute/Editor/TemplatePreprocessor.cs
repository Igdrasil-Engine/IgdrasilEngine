using System.Text.RegularExpressions;

namespace IgdrasilEngine.Editor;

public partial class TemplatePreprocessor
{
    public IReadOnlyDictionary<string, string> ProcessTemplate(string templateCode)
    {
        ushort generator = 0;
        var regex = GetTemplateRegex();
        var matches = regex.Matches(templateCode);
        if (matches.Count == 0) return new Dictionary<string, string>(
            [new KeyValuePair<string, string>("", templateCode)]
        );
        Dictionary<string, string> variants = [];
        Dictionary<string, Dictionary<string, (string template, string defaultValue, string[] values)>> groups = [];
        foreach (Match match in matches)
        {
            var template = match.Groups[0].Value;
            var key = match.Groups[1].Success 
                ? match.Groups[1].Value 
                : Convert.ToHexString(BitConverter.GetBytes(Random.Shared.NextInt64()));
            var defaultValue = match.Groups[2].Value;
            var values = match.Groups[3].Value
                .Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var group = match.Groups[4].Success
                ? match.Groups[4].Value.Trim()
                :$"{key}_{Convert.ToHexString(BitConverter.GetBytes(generator++))}";
            if (!groups.TryGetValue(group, out var templates))
                groups[group] = templates =
                    new Dictionary<string, (string template, string defaultValue, string[] values)>();
            templates[key] = (template, defaultValue, values.Append(defaultValue).Distinct().ToArray());
        }

        Dictionary<string, int> variantIndices = [];
        bool roundComplete;
        do
        {
            var code = templateCode;
            HashSet<string> markers = [];
            roundComplete = true;
            foreach (var (group, templates) in groups)
            {
                if (!variantIndices.TryGetValue(group, out var variantIndex))
                {
                    variantIndex = 0;
                    roundComplete = false;
                }
                else if (roundComplete)
                {
                    variantIndex++;
                    roundComplete = false;
                }
                var groupComplete = true;
                foreach (var (_, (_, _, values)) in templates)
                    if (variantIndex < int.Max(values.Length, 1))
                    {
                        groupComplete = false;
                        break;
                    }
                if (groupComplete)
                {
                    roundComplete = true;
                    variantIndices[group] = variantIndex = 0;
                }
                else variantIndices[group] = variantIndex;
                foreach (var (key, (template, defaultValue, values)) in templates)
                {
                    var localIndex = int.Min(variantIndex, values.Length);
                    var value = localIndex == values.Length ? defaultValue : values[localIndex];
                    var result = template;
                    var descIndex = result.IndexOf("//", StringComparison.Ordinal);
                    if (descIndex >= 0) result = result[..descIndex].TrimEnd();
                    
                    code = code.Replace(template, result.Replace(defaultValue, value));
                }
                markers.Add($"{group}-{variantIndices[group]}");
            }
            if (!roundComplete) variants.Add(string.Join("_", markers), code);
        } while (!roundComplete); 
        return variants;
    }
    
    [GeneratedRegex(
        @"^\s*?(?:#define (.+?)|return) (.+?)\s*\/\/\s*<<template>> \s*?(.+?)\s*?(?:<<group>> (.+?))?$", 
        RegexOptions.Multiline
    )]
    private partial Regex GetTemplateRegex();
}