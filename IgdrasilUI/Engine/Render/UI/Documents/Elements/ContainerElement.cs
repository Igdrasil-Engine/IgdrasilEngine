namespace IgdrasilEngine.Engine.Render.UI.Documents.Elements;

/// <summary>
/// Raw UI node with ordered children. Draw order, layout order, and hit testing depend on this order.
/// </summary>
public class ContainerElement : Element
{
    private readonly List<Element> _children = [];

    public IReadOnlyList<Element> Children => _children;

    public void Add(Element element) => Insert(_children.Count, element);

    public void Insert(int index, Element element)
    {
        ArgumentNullException.ThrowIfNull(element);
        if (element == this)
            throw new ArgumentException("Element cannot be added to itself.", nameof(element));
        if (element.Parent != null)
            throw new InvalidOperationException("Element already has a parent.");
        if (index < 0 || index > _children.Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        _children.Insert(index, element);
        element.Parent = this;
        OnAdd(element);
    }

    public bool Remove(Element element)
    {
        var index = _children.IndexOf(element);
        if (index < 0) return false;

        _children.RemoveAt(index);
        element.Parent = null;
        OnRemove(element);
        return true;
    }

    public IEnumerable<Element> Descendants(bool includeSelf = false)
    {
        if (includeSelf) yield return this;

        foreach (var child in _children)
        {
            yield return child;
            if (child is not ContainerElement container) continue;

            foreach (var descendant in container.Descendants())
                yield return descendant;
        }
    }

    protected virtual void OnAdd(Element element)
    {
        element.OnValueChange += OnChildValueChange;
        InvokeValueChange("child", element, null);
    }

    protected virtual void OnRemove(Element element)
    {
        element.OnValueChange -= OnChildValueChange;
        InvokeValueChange("child", null, element);
    }

    protected virtual void OnChildValueChange(Element source, string name, object? value, object? oldValue) =>
        InvokeValueChange(name, value, oldValue, source);
}
