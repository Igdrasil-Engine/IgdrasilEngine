namespace IgdrasilEngine.Engine.Render.UI.Styles;

public sealed class ComputedStyle
{
    private readonly Dictionary<StyleProperty, object?> _values;

    public ComputedStyle(IReadOnlyDictionary<StyleProperty, object?> values, ulong styleSheetVersion)
    {
        _values = new Dictionary<StyleProperty, object?>(values);
        StyleSheetVersion = styleSheetVersion;
    }

    public ulong StyleSheetVersion { get; }

    public IReadOnlyDictionary<StyleProperty, object?> Values => _values;

    public object? this[StyleProperty property] => _values.GetValueOrDefault(property);

    public bool TryGetValue(StyleProperty property, out object? value) =>
        _values.TryGetValue(property, out value);
}
