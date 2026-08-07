using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.ECS;

/// <summary>
/// Базовый класс для всех систем ECS
/// </summary>
public abstract class System : GameObject
{
    /// <summary>
    /// Активна ли система
    /// </summary>
    [SerializableField, ShowInInspector] public bool IsActive = true;
    
    /// <summary>
    /// Вызывается при старте системы для сущности
    /// </summary>
    /// <param name="entity">Сущность, для которой вызывается метод</param>
    public virtual void OnStart(Entity entity) {}
    /// <summary>
    /// Вызывается при обновлении системы для сущности
    /// </summary>
    /// <param name="entity">Сущность, для которой вызывается метод</param>
    /// <param name="deltaTime">Время, прошедшее с последнего обновления</param>
    public virtual void OnUpdate(Entity entity, float deltaTime) {}
    /// <summary>
    /// Вызывается при завершении работы системы для сущности
    /// </summary>
    /// <param name="entity">Сущность, для которой вызывается метод</param>
    public virtual void OnEnd(Entity entity) {}
    /// <summary>
    /// Вызывается при старте сцены
    /// </summary>
    public virtual void OnStartScene() {}
    /// <summary>
    /// Вызывается при обновлении сцены
    /// </summary>
    /// <param name="deltaTime">Время, прошедшее с последнего обновления</param>
    public virtual void OnUpdateScene(float deltaTime) {}
    /// <summary>
    /// Вызывается при завершении работы сцены
    /// </summary>
    public virtual void OnEndScene() {}
}