using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.References;
using IgdrasilEngine.Engine.IO.Serializables;
using IgdrasilEngine.Engine.Physics.Components;
using IgdrasilEngine.Engine.SceneManagement;

namespace IgdrasilEngine.Engine.ECS;

public sealed class Entity : GameObject, IAssetSerializable
{
    [SerializableField, ShowInInspector] public string Name = "";
    [SerializableField, ShowInInspector] public bool IsActive = true;
    private readonly Dictionary<Type, List<Component>> _components = new();

    [SerializableField("TaggedComponents")]
    private readonly Dictionary<string, Component> _taggedComponents = new();

    private bool _sceneActive;

    internal void StartScene()
    {
        if (_components.ContainsKey(typeof(Transform)))
            _components[typeof(Transform)].ForEach(transform =>
                SceneManager.Current?.Transforms.OptimizedAdd((Transform)transform));

        _sceneActive = true;
    }

    internal void EndScene()
    {
        if (_components.ContainsKey(typeof(Transform)))
            _components[typeof(Transform)].ForEach(transform =>
                SceneManager.Current?.Transforms.Remove((Transform)transform));

        _sceneActive = false;
    }

    public void AddComponent(string tag, Component component)
    {
        _taggedComponents[tag] = component;
        AddComponent(component);
    }

    public bool AddComponent(Component component)
    {
        var type = component.GetType();
        do
        {
            var attribute = type.GetCustomAttribute<LimitCountAttribute>();
            if (attribute != null 
                && _components.TryGetValue(type, out var typeComponents)
                && typeComponents.Count >= attribute.Count) 
                return false;
            
            type = type.BaseType;
        } while (type != null && type != typeof(Component));


        component.Entity = this;
        if (_sceneActive && component is Transform transform)
            SceneManager.Current?.Transforms.OptimizedAdd(transform);

        type = component.GetType();
        do
        {
            if (!_components.ContainsKey(type))
                _components.Add(type, []);
            _components[type].Add(component);
            type = type.BaseType;
        } while (type != null && type != typeof(Component));

        return true;
    }

    public void RemoveComponent(Component component)
    {
        component.Entity = null;
        if (_sceneActive && component is Transform transform)
            SceneManager.Current?.Transforms.Remove(transform);


        var type = component.GetType();
        do
        {
            if (_components.TryGetValue(type, out var components))
            {
                components.Remove(component);
                if (components.Count == 0)
                    _components.Remove(type);
            }

            type = type.BaseType;
        } while (type != null && type != typeof(Component));
    }

    public void RemoveComponent(string tag)
    {
        if (!_taggedComponents.TryGetValue(tag, out var component)) return;

        RemoveComponent(component);
        _taggedComponents.Remove(tag);
    }

    public Component GetComponentByTag(string tag)
    {
        return _taggedComponents[tag];
    }

    public T? GetComponent<T>() where T : Component
    {
        return _components.TryGetValue(typeof(T), out var components) && components.Count > 0 ? components[0] as T : null;
    }
    public bool TryGetComponent<T>([NotNullWhen(true)] out T? component) where T : Component
    {
        if (!_components.TryGetValue(typeof(T), out var components) || components.Count <= 0)
        {
            component = null;
            return false;
        }
        component = components[0] as T;
        return component != null;
    }

    public bool HasComponent<T>() where T : Component => 
        _components.TryGetValue(typeof(T), out var components) && components.Count > 0;

    public IEnumerable<T> GetComponents<T>() where T : Component => 
        _components.TryGetValue(typeof(T), out var components) 
            ? components.Cast<T>() : Array.Empty<T>();

    public bool TryGetComponents<T>([NotNullWhen(true)] out List<Component>? components) where T : Component => 
        _components.TryGetValue(typeof(T), out components);

    public IEnumerable<string> GetTags()
    {
        return _taggedComponents.Keys;
    }

    public IEnumerable<Component> GetComponents()
    {
        return _components.Values.SelectMany(list => list).Distinct();
    }

    void IAssetSerializable.Serialize(BundleDataBlock block, AssetBundle bundle, IDictionary<object, BundleDataBlock> blocks)
    {
        block.References.Add("Components", new ArrayReference(_components.Values.SelectMany(list =>
            list.Select(data => bundle.GenerateReference(data, blocks))).Distinct().ToList()));
    }

    void IAssetSerializable.Deserialize(BundleDataBlock block, AssetBundle bundle, IDictionary<Guid, object> objects)
    {
        var blockReference = block.References["Components"];
        if (blockReference is not ArrayReference array)
            throw new InvalidDataException("Invalid data of components!");
        foreach (var component in array.References.Select(reference => ((LinkReference)reference)
                     .Get(typeof(Component), guid => bundle.Deserialize(guid, objects)) as Component))
            if (component != null)
                AddComponent(component);
    }
}