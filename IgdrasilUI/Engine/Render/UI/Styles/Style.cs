using IgdrasilEngine.Engine.Utils;
using IgdrasilLogging.Engine.Logging;

namespace IgdrasilEngine.Engine.Render.UI.Styles;

public class Style
{
    private readonly Dictionary<StyleProperty, object?> _values = [];

    public static Style Empty => new();

    public IReadOnlyDictionary<StyleProperty, object?> Values => _values;

    public bool IsEmpty => _values.Count == 0;

    public object? this[StyleProperty property]
    {
        get => _values.GetValueOrDefault(property);
        set => _values[property] = value;
    }

    public bool TryGetValue(StyleProperty property, out object? value) =>
        _values.TryGetValue(property, out value);

    public static Style Parse(string style, ILogger? logger = null)
    {
        var styleObj = new Style();
        foreach (var pair in style.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var split = pair.Split(':', 2, StringSplitOptions.TrimEntries);
            if (split.Length != 2)
            {
                logger?.Warning($"Invalid style declaration: {pair}");
                continue;
            }

            var key = string.Join("", split[0]
                .Split(['_', '-'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => s[..1].ToUpperInvariant() + s[1..]));

            if (!Enum.TryParse(key, out StyleProperty property))
            {
                logger?.Warning($"Unknown style property: {key}");
                continue;
            }

            styleObj._values[property] = split[1];
        }

        return styleObj;
    }

    public Style Clone()
    {
        var style = new Style();
        foreach (var (key, value) in _values)
            style._values[key] = value;
        return style;
    }

    public Style Merge(Style style)
    {
        foreach (var (key, value) in style._values)
            _values[key] = value;
        return this;
    }

    public Style Merged(Style style) => Clone().Merge(style);

    public override string ToString()
    {
        return string.Join(";", _values.Select(x =>
            $"{x.Key.ToString().SplitCamelCase(false, "-")}: {x.Value}"
        ));
    }
}
