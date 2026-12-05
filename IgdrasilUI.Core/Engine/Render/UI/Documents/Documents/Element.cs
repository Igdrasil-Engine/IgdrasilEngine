using IgdrasilEngine.Engine.Render.UI.Styles;
using IgdrasilEngine.Engine.Render.UI.Events;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.Render.UI.Documents;

/// <summary>
/// Represents a raw UI document node. Rendering, layout, and computed style data live in UiRuntime caches.
/// </summary>
public class Element
{
    private string? _id;
    private string[] _classes = [];
    private readonly Dictionary<string, string?> _attributes = [];
    private Style _style = global::IgdrasilEngine.Engine.Render.UI.Styles.Style.Empty;
    private string _tagName = "element";
    private UiElementState _state;

    public long Uid { get; } = UID.GenerateLong();

    public Element? Parent { get; internal set; }

    public string TagName
    {
        get => _tagName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Tag name cannot be empty or whitespace.");

            var old = _tagName;
            _tagName = value.Trim();
            InvokeValueChange("tag", _tagName, old);
        }
    }

    public string? Id
    {
        get => _id;
        set
        {
            if (_id == value) return;
            var old = _id;
            _id = value;
            InvokeValueChange("id", value, old);
        }
    }

    public string[] ClassList
    {
        get => _classes;
        set
        {
            var clear = value
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Trim())
                .Distinct()
                .ToArray();

            if (_classes.SequenceEqual(clear)) return;
            var old = _classes;
            _classes = clear;
            InvokeValueChange("class", clear, old);
        }
    }

    public string Class
    {
        get => string.Join(" ", ClassList);
        set => ClassList = value.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    public Style StyleObject
    {
        get => _style;
        set
        {
            if (ReferenceEquals(_style, value)) return;
            var old = _style;
            _style = value;
            InvokeValueChange("style", value, old);
        }
    }

    public string Style
    {
        get => StyleObject.ToString();
        set => StyleObject = Styles.Style.Parse(value);
    }

    public IReadOnlyDictionary<string, string?> Attributes => _attributes;

    public string? GetAttribute(string name) => _attributes.GetValueOrDefault(name);

    public void SetAttribute(string name, string? value)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Attribute name cannot be empty or whitespace.", nameof(name));

        name = name.Trim();
        switch (name)
        {
            case "id":
                Id = value;
                return;
            case "class":
                Class = value ?? string.Empty;
                return;
            case "style":
                Style = value ?? string.Empty;
                return;
        }

        _attributes.TryGetValue(name, out var old);
        if (old == value && _attributes.ContainsKey(name)) return;
        _attributes[name] = value;
        InvokeValueChange("attribute", value, old);
    }

    public bool RemoveAttribute(string name)
    {
        if (!_attributes.TryGetValue(name, out var old)) return false;

        _attributes.Remove(name);
        InvokeValueChange("attribute", null, old);
        return true;
    }

    public UiElementState State
    {
        get => _state;
        set
        {
            if (_state == value) return;
            var old = _state;
            _state = value;
            InvokeValueChange("state", value, old);
        }
    }

    public bool IsHovered
    {
        get => HasState(UiElementState.Hover);
        set => SetState(UiElementState.Hover, value);
    }

    public bool IsActive
    {
        get => HasState(UiElementState.Active);
        set => SetState(UiElementState.Active, value);
    }

    public bool IsFocused
    {
        get => HasState(UiElementState.Focus);
        set => SetState(UiElementState.Focus, value);
    }

    public bool IsDisabled
    {
        get => HasState(UiElementState.Disabled);
        set => SetState(UiElementState.Disabled, value);
    }

    public bool HasState(UiElementState state) => (State & state) == state;

    public void SetState(UiElementState state, bool enabled)
    {
        State = enabled ? State | state : State & ~state;
    }

    public void Dispatch(UiEvent uiEvent)
    {
        UiEventDispatcher.Bubble(this, uiEvent, (element, e) => element.OnEvent?.Invoke(element, e));
    }

    protected void InvokeValueChange(string name, object? value, object? oldValue, Element? element = null) =>
        OnValueChange?.Invoke(element ?? this, name, value, oldValue);

    public event Action<Element, string, object?, object?>? OnValueChange;
    public event Action<Element, UiEvent>? OnEvent;
    public event Action<Element, UiPointerEvent>? OnPointerEnter;
    public event Action<Element, UiPointerEvent>? OnPointerLeave;
    public event Action<Element, UiPointerEvent>? OnPointerMove;
    public event Action<Element, UiPointerEvent>? OnPointerDown;
    public event Action<Element, UiPointerEvent>? OnPointerUp;
    public event Action<Element, UiPointerEvent>? OnClick;

    public void RaisePointerEnter(UiPointerEvent e)
    {
        IsHovered = true;
        Dispatch(e);
        OnPointerEnter?.Invoke(this, e);
    }

    public void RaisePointerLeave(UiPointerEvent e)
    {
        IsHovered = false;
        IsActive = false;
        Dispatch(e);
        OnPointerLeave?.Invoke(this, e);
    }

    public void RaisePointerMove(UiPointerEvent e)
    {
        Dispatch(e);
        OnPointerMove?.Invoke(this, e);
    }

    public void RaisePointerDown(UiPointerEvent e)
    {
        if (IsDisabled) return;
        IsActive = true;
        Dispatch(e);
        OnPointerDown?.Invoke(this, e);
    }

    public void RaisePointerUp(UiPointerEvent e)
    {
        if (IsDisabled) return;
        var wasActive = IsActive;
        IsActive = false;
        Dispatch(e);
        OnPointerUp?.Invoke(this, e);
        if (wasActive && IsHovered)
            OnClick?.Invoke(this, e);
    }
}
