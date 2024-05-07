namespace IgdrasilEngine.Engine.Core.ECS;

public class Entity
{
    public bool IsActive = true;
    private readonly Dictionary<Type, List<Component>> _components = new();

    public void AddComponent(Component component)
    {
        var type = component.GetType();
        if (!_components.ContainsKey(type))
            _components.Add(type, new List<Component>());
        _components[type].Add(component);
    }

    public T? GetFirstComponent<T>() where T : Component
    {
        return _components.TryGetValue(typeof(T), out var components) ? components[0] as T : null;
    }
    
    public IEnumerator<Component>? GetComponents<T>() where T : Component
    {
        if (_components.TryGetValue(typeof(T), out var components))
            return components.GetEnumerator();
        return null;
    }
    
}