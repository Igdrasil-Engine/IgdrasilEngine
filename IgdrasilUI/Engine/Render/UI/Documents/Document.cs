using IgdrasilEngine.Engine.Render.UI.Documents.Elements;

namespace IgdrasilEngine.Engine.Render.UI.Documents;

/// <summary>
/// Root raw UI document. It owns query indexes, but keeps computed/render data out of the DOM.
/// </summary>
public class Document : ContainerElement
{
    private readonly Dictionary<string, Element> _ids = [];
    private readonly Dictionary<string, HashSet<Element>> _classes = [];

    public IEnumerable<Element> Query(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return [];

        return query[0] switch
        {
            '#' => _ids.TryGetValue(query[1..], out var e) ? [e] : [],
            '.' => _classes.TryGetValue(query[1..], out var elements) ? elements : [],
            _ => Descendants(true).Where(e => e.TagName == query)
        };
    }

    private static IEnumerable<Element> Flatten(Element element)
    {
        yield return element;
        if (element is not ContainerElement container) yield break;

        foreach (var child in container.Children)
        foreach (var descendant in Flatten(child))
            yield return descendant;
    }

    private void LoadElementData(Element element)
    {
        foreach (var item in Flatten(element))
        {
            if (item.Id != null) _ids[item.Id] = item;
            foreach (var c in item.ClassList)
            {
                if (!_classes.TryGetValue(c, out var list))
                    list = _classes[c] = [];
                list.Add(item);
            }
        }
    }

    private void UnloadElementData(Element element)
    {
        foreach (var item in Flatten(element))
        {
            if (item.Id != null && _ids.TryGetValue(item.Id, out var indexed) && ReferenceEquals(indexed, item))
                _ids.Remove(item.Id);

            foreach (var c in item.ClassList)
            {
                if (!_classes.TryGetValue(c, out var list)) continue;
                list.Remove(item);
                if (list.Count == 0) _classes.Remove(c);
            }
        }
    }

    protected override void OnAdd(Element element)
    {
        LoadElementData(element);
        base.OnAdd(element);
    }

    protected override void OnRemove(Element element)
    {
        UnloadElementData(element);
        base.OnRemove(element);
    }

    protected override void OnChildValueChange(Element source, string name, object? value, object? oldValue)
    {
        switch (name)
        {
            case "id" when oldValue is string oldId &&
                           _ids.TryGetValue(oldId, out var indexed) &&
                           ReferenceEquals(indexed, source):
                _ids.Remove(oldId);
                if (value is string replacementId) _ids[replacementId] = source;
                break;

            case "id" when value is string addedId:
                _ids[addedId] = source;
                break;

            case "class":
                if (oldValue is string[] oldClasses)
                {
                    foreach (var c in oldClasses)
                    {
                        if (!_classes.TryGetValue(c, out var list)) continue;
                        list.Remove(source);
                        if (list.Count == 0) _classes.Remove(c);
                    }
                }

                if (value is string[] classes)
                {
                    foreach (var c in classes)
                    {
                        if (!_classes.TryGetValue(c, out var list))
                            list = _classes[c] = [];
                        list.Add(source);
                    }
                }

                break;

            case "child" when value is Element child:
                LoadElementData(child);
                break;

            case "child" when oldValue is Element child:
                UnloadElementData(child);
                break;
        }

        base.OnChildValueChange(source, name, value, oldValue);
    }
}
