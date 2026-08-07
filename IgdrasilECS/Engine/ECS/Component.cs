using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS.Events;

namespace IgdrasilEngine.Engine.ECS;

/// <summary>
/// Базовый класс для всех компонентов ECS системы
/// </summary>
public abstract class Component : GameObject
{
    /// <summary>
    /// Сущность, к которой прикреплен этот компонент
    /// </summary>
    [SerializableField] public virtual Entity? Entity { get; protected internal set; }
    
    /// <summary>
    /// Событие, вызываемое при изменении состояния компонента
    /// </summary>
    [SerializableField] public GameEvent<Component> OnChange { get; protected set; } = new();
}