using System.Reflection;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Scripting;

namespace IgdrasilEngine.Engine.Scripting.Modules.ECS;

/// <summary>
/// Модуль для динамического создания компонентов из скриптов
/// </summary>
/// <typeparam name="T">Тип интерфейса модуля</typeparam>
public class ECSComponentFactoryModule<T> : Module<T> where T : IModuleInterface
{
    private readonly Assembly[] _assemblies;
    
    /// <summary>
    /// Имя модуля в системе скриптинга
    /// </summary>
    public override string Name => "ecs.factory";
    
    /// <summary>
    /// Описание модуля
    /// </summary>
    public override string Description => "Component factory for dynamic creation";
    
    /// <summary>
    /// Порядок инициализации (после основного ECS модуля)
    /// </summary>
    public override int InitializationOrder => 11;
    
    /// <summary>
    /// Создает модуль фабрики компонентов
    /// </summary>
    /// <param name="assemblies">Сборки для поиска типов компонентов</param>
    public ECSComponentFactoryModule(params Assembly[] assemblies)
    {
        _assemblies = assemblies.Length > 0 
            ? assemblies 
            : new[] { Assembly.GetExecutingAssembly() };
    }
    
    /// <summary>
    /// Инициализирует модуль и регистрирует функции фабрики
    /// </summary>
    /// <param name="moduleInterface">Интерфейс модуля</param>
    public override void Initialize(T moduleInterface)
    {
        // Регистрация всех типов компонентов
        var componentTypes = GetAllComponentTypes().ToList();
        
        moduleInterface.RegisterValue("componentTypes", 
            componentTypes.ToDictionary(t => t.Name, t => t));
        
        // Фабрика компонентов
        moduleInterface.RegisterFunction("createComponent", 
            (string typeName) => CreateComponent(componentTypes, typeName));
        
        moduleInterface.RegisterFunction("createComponentWithParams", 
            (string typeName, object[] parameters) => 
                CreateComponentWithParams(componentTypes, typeName, parameters));
        
        // Рефлексия компонентов - поля
        moduleInterface.RegisterFunction("getComponentFields", 
            (Component component) => GetComponentFields(component));
        
        moduleInterface.RegisterFunction("setComponentField", 
            (Component component, string fieldName, object value) => 
                SetComponentField(component, fieldName, value));
        
        moduleInterface.RegisterFunction("getComponentField", 
            (Component component, string fieldName) => 
                GetComponentField(component, fieldName));
        
        // Рефлексия компонентов - свойства
        moduleInterface.RegisterFunction("getComponentProperties", 
            (Component component) => GetComponentProperties(component));
        
        moduleInterface.RegisterFunction("setComponentProperty", 
            (Component component, string propertyName, object value) => 
                SetComponentProperty(component, propertyName, value));
        
        moduleInterface.RegisterFunction("getComponentProperty", 
            (Component component, string propertyName) => 
                GetComponentProperty(component, propertyName));
        
        // Информация о типах
        moduleInterface.RegisterFunction("getComponentType", 
            (Component component) => component.GetType());
        
        moduleInterface.RegisterFunction("getComponentTypeName", 
            (Component component) => component.GetType().Name);
        
        moduleInterface.RegisterFunction("getAllComponentTypeNames", 
            () => componentTypes.Select(t => t.Name).ToArray());
    }
    
    /// <summary>
    /// Получает все типы компонентов из указанных сборок
    /// </summary>
    private IEnumerable<Type> GetAllComponentTypes()
    {
        return _assemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => t.IsSubclassOf(typeof(Component)) && !t.IsAbstract);
    }
    
    /// <summary>
    /// Создает компонент по имени типа
    /// </summary>
    private Component? CreateComponent(IEnumerable<Type> types, string typeName)
    {
        if (string.IsNullOrEmpty(typeName))
            throw new ArgumentException("Component type name cannot be null or empty", nameof(typeName));
            
        var type = types.FirstOrDefault(t => 
            t.Name == typeName || t.FullName == typeName);
        
        if (type == null)
            throw new InvalidOperationException($"Component type '{typeName}' not found");
        
        return Activator.CreateInstance(type) as Component;
    }
    
    /// <summary>
    /// Создает компонент с параметрами конструктора
    /// </summary>
    private Component? CreateComponentWithParams(
        IEnumerable<Type> types, string typeName, object[] parameters)
    {
        if (string.IsNullOrEmpty(typeName))
            throw new ArgumentException("Component type name cannot be null or empty", nameof(typeName));
        
        var type = types.FirstOrDefault(t => 
            t.Name == typeName || t.FullName == typeName);
        
        if (type == null)
            throw new InvalidOperationException($"Component type '{typeName}' not found");
        
        try
        {
            return Activator.CreateInstance(type, parameters) as Component;
        }
        catch (MissingMethodException ex)
        {
            throw new InvalidOperationException(
                $"Component type '{typeName}' does not have a constructor accepting the provided parameters", ex);
        }
    }
    
    /// <summary>
    /// Получает все публичные поля компонента
    /// </summary>
    private Dictionary<string, object?> GetComponentFields(Component component)
    {
        return component.GetType()
            .GetFields(BindingFlags.Public | BindingFlags.Instance)
            .ToDictionary(f => f.Name, f => f.GetValue(component));
    }
    
    /// <summary>
    /// Устанавливает значение поля компонента
    /// </summary>
    private void SetComponentField(Component component, string fieldName, object value)
    {
        var field = component.GetType()
            .GetField(fieldName, BindingFlags.Public | BindingFlags.Instance);
        field?.SetValue(component, value);
    }
    
    /// <summary>
    /// Получает значение поля компонента
    /// </summary>
    private object? GetComponentField(Component component, string fieldName)
    {
        var field = component.GetType()
            .GetField(fieldName, BindingFlags.Public | BindingFlags.Instance);
        return field?.GetValue(component);
    }
    
    /// <summary>
    /// Получает все публичные свойства компонента
    /// </summary>
    private Dictionary<string, object?> GetComponentProperties(Component component)
    {
        return component.GetType()
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead)
            .ToDictionary(p => p.Name, p => p.GetValue(component));
    }
    
    /// <summary>
    /// Устанавливает значение свойства компонента
    /// </summary>
    private void SetComponentProperty(Component component, string propertyName, object value)
    {
        var property = component.GetType()
            .GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
        if (property != null && property.CanWrite)
        {
            property.SetValue(component, value);
        }
    }
    
    /// <summary>
    /// Получает значение свойства компонента
    /// </summary>
    private object? GetComponentProperty(Component component, string propertyName)
    {
        var property = component.GetType()
            .GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
        return property?.GetValue(component);
    }
}
