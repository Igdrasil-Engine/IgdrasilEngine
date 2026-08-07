using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.References;
using IgdrasilEngine.Engine.IO.Serializables;

namespace IgdrasilEngine.Engine.ECS;
/// <summary>
/// Сущность в ECS системе, содержащая компоненты и управляющая ими
/// </summary>
public sealed class Entity : GameObject, IAssetSerializable
{
    /// <summary>
    /// Имя сущности в системе ECS
    /// </summary>
    [SerializableField, ShowInInspector] public string Name = "";
    /// <summary>
    /// Активна ли сущность в системе ECS
    /// </summary>
    [SerializableField, ShowInInspector] public bool IsActive = true;
    /// <summary>
    /// Компоненты, прикрепленные к этой сущности
    /// </summary>
    private readonly Dictionary<Type, List<Component>> _components = [];

    /// <summary>
    /// Компоненты с тегами для быстрого доступа
    /// </summary>
    [SerializableField("TaggedComponents")]
    private readonly Dictionary<string, Component> _taggedComponents = [];

    /// <summary>
    /// Добавляет компонент с указанным тегом к сущности
    /// </summary>
    /// <param name="tag">Тег компонента</param>
    /// <param name="component">Компонент для добавления</param>
    public void AddComponent(string tag, Component component)
    {
        _taggedComponents[tag] = component;
        AddComponent(component);
    }
    /// <summary>
    /// Добавляет компонент к сущности
    /// </summary>
    /// <param name="component">Компонент для добавления</param>
    /// <returns>Возвращает true, если компонент успешно добавлен, иначе false</returns>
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
        OnComponentAdded?.Invoke(component);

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
    /// <summary>
    /// Удаляет компонент из сущности
    /// </summary>
    /// <param name="component">Компонент для удаления</param>
    public void RemoveComponent(Component component)
    {
        component.Entity = null;
        OnComponentRemoved?.Invoke(component);
        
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

    /// <summary>
    /// Удаляет компонент с указанным тегом из сущности
    /// </summary>
    /// <param name="tag">Тег компонента</param>
    public void RemoveComponent(string tag)
    {
        if (!_taggedComponents.TryGetValue(tag, out var component)) return;

        RemoveComponent(component);
        _taggedComponents.Remove(tag);
    }
    /// <summary>
    /// Получает компонент по указанному тегу
    /// </summary>
    /// <param name="tag">Тег компонента</param>
    public Component GetComponentByTag(string tag)
    {
        return _taggedComponents[tag];
    }
    /// <summary>
    /// Получает компонент типа T
    /// </summary>
    /// <typeparam name="T">Тип компонента</typeparam>
    /// <returns>Компонент типа T или null, если компонент не найден</returns>
    public T? GetComponent<T>() where T : Component => 
        _components.TryGetValue(typeof(T), out var components) 
        && components.Count > 0 ? components[0] as T : null;

    /// <summary>
    /// Пытается получить компонент типа T
    /// </summary>
    /// <typeparam name="T">Тип компонента</typeparam>
    /// <param name="component">Выходной параметр для компонента</param>
    /// <returns>True, если компонент найден, иначе false</returns>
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
    /// <summary>
    /// Проверяет, есть ли у сущности компонент типа T
    /// </summary>
    /// <typeparam name="T">Тип компонента</typeparam>
    /// <returns>True, если компонент существует, иначе false</returns>
    public bool HasComponent<T>() where T : Component => 
        _components.TryGetValue(typeof(T), out var components) && components.Count > 0;
    /// <summary>
    /// Получает все компоненты типа T
    /// </summary>
    /// <typeparam name="T">Тип компонента</typeparam>
    /// <returns>Перечисление компонентов типа T</returns>
    public IEnumerable<T> GetComponents<T>() where T : Component => 
        _components.TryGetValue(typeof(T), out var components) 
            ? components.Cast<T>() : [];

    /// <summary>
    /// Пытается получить все компоненты типа T
    /// </summary>
    /// <typeparam name="T">Тип компонента</typeparam>
    /// <param name="components">Выходной параметр для списка компонентов</param>
    /// <returns>True, если компоненты найдены, иначе false</returns>
    public bool TryGetComponents<T>([NotNullWhen(true)] out List<Component>? components) where T : Component => 
        _components.TryGetValue(typeof(T), out components);

    /// <summary>
    /// Получает все теги компонентов в сущности
    /// </summary>
    /// <returns>Перечисление тегов компонентов</returns>
    public IEnumerable<string> GetTags() => _taggedComponents.Keys;

    /// <summary>
    /// Получает все компоненты сущности
    /// </summary>
    /// <returns>Перечисление компонентов сущности</returns>
    public IEnumerable<Component> GetComponents() => 
    _components.Values.SelectMany(list => list).Distinct();
    /// <summary>
    /// Сериализация сущности в блок данных
    /// </summary>
    /// <param name="block">Блок данных для сериализации</param>
    /// <param name="bundle">Пакет активов</param>
    /// <param name="blocks">Словарь блоков данных</param>
    void IAssetSerializable.Serialize(BundleDataBlock block, AssetBundle bundle, IDictionary<object, BundleDataBlock> blocks) => 
        block.References.Add("Components", new ArrayReference([.. _components.Values.SelectMany(list =>
            list.Select(data => bundle.GenerateReference(data, blocks))).Distinct()]));

    /// <summary>
    /// Десериализация сущности из блока данных
    /// </summary>
    /// <param name="block">Блок данных для десериализации</param>
    /// <param name="bundle">Пакет активов</param>
    /// <param name="objects">Словарь объектов</param>
    /// <exception cref="InvalidDataException">Выбрасывается, если данные компонентов недействительны</exception>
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
    /// <summary>
    /// Событие, вызываемое при добавлении компонента к сущности
    /// </summary>
    public event Action<Component>? OnComponentAdded;
    /// <summary>
    /// Событие, вызываемое при удалении компонента из сущности
    /// </summary>
    public event Action<Component>? OnComponentRemoved;
}