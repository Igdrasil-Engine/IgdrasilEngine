using IgdrasilEngine.Engine.Render.UI.Documents;
using IgdrasilEngine.Engine.Render.UI.Events;

namespace IgdrasilEngine.Engine.Render.UI.Styles;

public class StyleSheet
{
    private readonly List<StyleRule> _rules = [];

    public IReadOnlyList<StyleRule> Rules => _rules;

    public ulong Version { get; private set; }

    public void AddRule(string selector, Style style)
    {
        _rules.Add(new StyleRule(selector, style));
        IncrementVersion();
    }

    public void Clear()
    {
        _rules.Clear();
        IncrementVersion();
    }

    public Style GetMatchedStyle(Element element)
    {
        var result = Style.Empty;
        foreach (var rule in _rules)
        {
            if (rule.Matches(element))
                result.Merge(rule.Style);
        }

        return result;
    }

    private void IncrementVersion()
    {
        Version++;
        Changed?.Invoke(this);
    }

    public event Action<StyleSheet>? Changed;
}

public sealed class StyleRule(string selector, Style style)
{
    public string Selector { get; } = selector;
    public Style Style { get; } = style;

    public bool Matches(Element element)
    {
        var selector = Selector.Trim();
        var pseudoSeparator = selector.IndexOf(':');
        var pseudo = pseudoSeparator >= 0 ? selector[(pseudoSeparator + 1)..] : null;
        var baseSelector = pseudoSeparator >= 0 ? selector[..pseudoSeparator] : selector;

        return MatchesBaseSelector(element, baseSelector) && MatchesPseudoSelector(element, pseudo);
    }

    private static bool MatchesBaseSelector(Element element, string selector)
    {
        if (string.IsNullOrWhiteSpace(selector) || selector == "*") return true;
        if (selector.StartsWith('#')) return element.Id == selector[1..];
        if (selector.StartsWith('.')) return element.ClassList.Contains(selector[1..]);
        return element.TagName == selector;
    }

    private static bool MatchesPseudoSelector(Element element, string? pseudo)
    {
        return pseudo switch
        {
            null or "" => true,
            "hover" => element.HasState(UiElementState.Hover),
            "active" or "pressed" => element.HasState(UiElementState.Active),
            "focus" or "focused" => element.HasState(UiElementState.Focus),
            "disabled" => element.HasState(UiElementState.Disabled),
            "enabled" => !element.HasState(UiElementState.Disabled),
            _ => false
        };
    }
}
