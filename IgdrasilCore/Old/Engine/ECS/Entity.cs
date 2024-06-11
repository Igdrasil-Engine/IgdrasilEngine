using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.Objects.Components;
using IgdrasilEngine.Engine.SceneManagement;

namespace IgdrasilEngine.Engine.ECS;

public sealed class Entity : GameObject
{
    [SerializableField] public bool IsActive = true;
    [SerializableField] private readonly Dictionary<Type, List<Component>> _components = new();
    [SerializableField] private readonly Dictionary<string, Component> _taggedComponents = new();

    private bool _sceneActive;
    internal void StartScene()
    {
        _components[typeof(Transform)].ForEach(transform => 
            SceneManager.Current?.Bvh2D.SafeOptimizedAdd((Transform)transform));
        
        _sceneActive = true;
    }
    internal void EndScene()
    {
        _components[typeof(Transform)].ForEach(transform => 
            SceneManager.Current?.Bvh2D.SafeRemove((Transform)transform));
        
        _sceneActive = false;
    }
    
    public void AddComponent(string tag, Component component)
    {
        _taggedComponents[tag] = component;
        AddComponent(component);
    }
    
    public void AddComponent(Component component)
    {
        if (_sceneActive && component is Transform transform)
            SceneManager.Current?.Bvh2D.SafeOptimizedAdd(transform);
        
        var type = component.GetType();
        do
        {
            if (!_components.ContainsKey(type))
                _components.Add(type, new List<Component>());
            _components[type].Add(component);
            type = type.BaseType;
        } while (type != null && type != typeof(Component));
    }
    
    public void RemoveComponent(Component component)
    {
        if (_sceneActive && component is Transform transform)
            SceneManager.Current?.Bvh2D.SafeRemove(transform);
        
        
        var type = component.GetType();
        do
        {
            if (_components.TryGetValue(type, out var components))
                components.Remove(component);
            type = type.BaseType;
        } while (type != null && type != typeof(Component));
    }
    
    public void RemoveComponent(string tag)
    {
        if (!_taggedComponents.ContainsKey(tag)) return;
        
        RemoveComponent(_taggedComponents[tag]);
        _taggedComponents.Remove(tag);
    }
    
    public Component GetComponentByTag(string tag)
    {
        return _taggedComponents[tag];
    }
    public T? GetFirstComponent<T>() where T : Component
    {
        return _components.TryGetValue(typeof(T), out var components) ? components[0] as T : null;
    }
    public bool HasComponent<T>() where T : Component
    {
        return _components.TryGetValue(typeof(T), out var components) && components.Count > 0;
    }
    
    public IEnumerator<Component>? GetComponents<T>() where T : Component
    {
        if (_components.TryGetValue(typeof(T), out var components))
            return components.GetEnumerator();
        return null;
    }

    public IEnumerator<string> GetTags()
    {
        return _taggedComponents.Keys.GetEnumerator();
    }
    public IEnumerator<List<Component>> GetComponents()
    {
        return _components.Values.GetEnumerator();
    }
    
}