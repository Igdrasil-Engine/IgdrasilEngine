using System;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Scripting;

namespace IgdrasilEngine.Engine.Scripting.Modules.ECS;

/// <summary>
/// Модуль для интеграции системы событий ECS (без сценовых событий)
/// </summary>
/// <typeparam name="T">Тип интерфейса модуля</typeparam>
public class ECSEventsModule<T> : Module<T> where T : IModuleInterface
{
    /// <summary>
    /// Имя модуля в системе скриптинга
    /// </summary>
    public override string Name => "ecs.events";
    
    /// <summary>
    /// Описание модуля
    /// </summary>
    public override string Description => "ECS event system integration";
    
    /// <summary>
    /// Порядок инициализации
    /// </summary>
    public override int InitializationOrder => 12;
    
    /// <summary>
    /// Инициализирует модуль и регистрирует функции для работы с событиями
    /// </summary>
    /// <param name="moduleInterface">Интерфейс модуля</param>
    public override void Initialize(T moduleInterface)
    {
        // === События сущности ===
        
        moduleInterface.RegisterFunction("onComponentAdded", 
            (Entity entity, Action<Component> callback) => 
            {
                if (entity == null)
                    throw new ArgumentNullException(nameof(entity));
                entity.OnComponentAdded += callback;
                return callback;
            });
        
        moduleInterface.RegisterFunction("onComponentRemoved", 
            (Entity entity, Action<Component> callback) => 
            {
                if (entity == null)
                    throw new ArgumentNullException(nameof(entity));
                entity.OnComponentRemoved += callback;
                return callback;
            });
        
        moduleInterface.RegisterFunction("offComponentAdded", 
            (Entity entity, Action<Component> callback) => 
            {
                if (entity == null)
                    throw new ArgumentNullException(nameof(entity));
                entity.OnComponentAdded -= callback;
                return true;
            });
        
        moduleInterface.RegisterFunction("offComponentRemoved", 
            (Entity entity, Action<Component> callback) => 
            {
                if (entity == null)
                    throw new ArgumentNullException(nameof(entity));
                entity.OnComponentRemoved -= callback;
                return true;
            });
        
        // === События компонентов ===
        
        moduleInterface.RegisterFunction("subscribeComponentChange", 
            (Component component, Action<Component> callback) => 
            {
                if (component == null)
                    throw new ArgumentNullException(nameof(component));
                component.OnChange.Add(callback);
                return callback;
            });
        
        moduleInterface.RegisterFunction("unsubscribeComponentChange", 
            (Component component, Action<Component> callback) => 
            {
                if (component == null)
                    throw new ArgumentNullException(nameof(component));
                component.OnChange.Remove(callback);
                return true;
            });
        
        moduleInterface.RegisterFunction("invokeComponentChange", 
            (Component component) => 
            {
                if (component == null)
                    throw new ArgumentNullException(nameof(component));
                component.OnChange.Invoke(component);
                return true;
            });
    }
}
