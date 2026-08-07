using System;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Scripting;
using ECSSystem = IgdrasilEngine.Engine.ECS.System;

namespace IgdrasilEngine.Engine.Scripting.Modules.ECS;

/// <summary>
/// Модуль для интеграции ECS в скриптинг без привязки к SceneManager.
/// Предоставляет чистые операции над сущностями и компонентами; управление сценой вынесено в SceneSystem модули.
/// </summary>
/// <typeparam name="T">Тип интерфейса модуля</typeparam>
public class ECSModule<T> : Module<T> where T : IModuleInterface
{
    /// <summary>
    /// Имя модуля в системе скриптинга
    /// </summary>
    public override string Name => "ecs";
    
    /// <summary>
    /// Описание модуля
    /// </summary>
    public override string Description => "Entity Component System integration (scene-agnostic)";
    
    /// <summary>
    /// Порядок инициализации (раньше других модулей)
    /// </summary>
    public override int InitializationOrder => 10;
    
    /// <summary>
    /// Инициализирует модуль и регистрирует все функции ECS
    /// </summary>
    /// <param name="moduleInterface">Интерфейс модуля</param>
    public override void Initialize(T moduleInterface)
    {
        // Регистрация базовых типов
        moduleInterface.RegisterClass("Entity", typeof(Entity));
        moduleInterface.RegisterClass("Component", typeof(Component));
        moduleInterface.RegisterClass("System", typeof(ECSSystem));
        
        // === Функции для работы с сущностями ===

        moduleInterface.RegisterFunction("createEntity", (string name) => 
        {
            return new Entity { Name = name };
        });

        // === Функции для работы с компонентами ===
        
        moduleInterface.RegisterFunction("addComponent", 
            (Entity entity, Component component) => 
            {
                if (entity == null)
                    throw new ArgumentNullException(nameof(entity));
                entity.AddComponent(component);
                return component;
            });
        
        moduleInterface.RegisterFunction("removeComponent", 
            (Entity entity, Component component) => 
            {
                if (entity == null)
                    throw new ArgumentNullException(nameof(entity));
                entity.RemoveComponent(component);
            });
        
        moduleInterface.RegisterFunction("getComponent", 
            (Entity entity, Type componentType) => 
            {
                if (entity == null)
                    throw new ArgumentNullException(nameof(entity));
                var method = typeof(Entity).GetMethod("GetComponent");
                if (method == null)
                    throw new InvalidOperationException("Entity.GetComponent method not found");
                var genericMethod = method.MakeGenericMethod(componentType);
                return genericMethod.Invoke(entity, null);
            });
        
        moduleInterface.RegisterFunction("hasComponent", 
            (Entity entity, Type componentType) =>
            {
                if (entity == null)
                    throw new ArgumentNullException(nameof(entity));
                var method = typeof(Entity).GetMethod("HasComponent");
                if (method == null)
                    throw new InvalidOperationException("Entity.HasComponent method not found");
                var genericMethod = method.MakeGenericMethod(componentType);
                return genericMethod.Invoke(entity, null) ?? false;
            });
        
        moduleInterface.RegisterFunction("getComponents", 
            (Entity entity, Type componentType) =>
            {
                if (entity == null)
                    throw new ArgumentNullException(nameof(entity));
                var method = typeof(Entity).GetMethod("GetComponents");
                if (method == null)
                    throw new InvalidOperationException("Entity.GetComponents method not found");
                var genericMethod = method.MakeGenericMethod(componentType);
                return genericMethod.Invoke(entity, null) ?? Array.Empty<Component>();
            });
        
        moduleInterface.RegisterFunction("getAllComponents", 
            (Entity entity) => 
            {
                if (entity == null)
                    throw new ArgumentNullException(nameof(entity));
                return entity.GetComponents().ToArray();
            });
        
        // === Функции для работы с тегами компонентов ===
        
        moduleInterface.RegisterFunction("addComponentWithTag", 
            (Entity entity, string tag, Component component) => 
            {
                if (entity == null)
                    throw new ArgumentNullException(nameof(entity));
                if (string.IsNullOrEmpty(tag))
                    throw new ArgumentException("Tag cannot be null or empty", nameof(tag));
                entity.AddComponent(tag, component);
                return component;
            });
        
        moduleInterface.RegisterFunction("getComponentByTag", 
            (Entity entity, string tag) => 
            {
                if (entity == null)
                    throw new ArgumentNullException(nameof(entity));
                return entity.GetComponentByTag(tag);
            });
        
        moduleInterface.RegisterFunction("removeComponentByTag", 
            (Entity entity, string tag) => 
            {
                if (entity == null)
                    throw new ArgumentNullException(nameof(entity));
                entity.RemoveComponent(tag);
            });
        
        moduleInterface.RegisterFunction("getComponentTags", 
            (Entity entity) => 
            {
                if (entity == null)
                    throw new ArgumentNullException(nameof(entity));
                return entity.GetTags().ToArray();
            });
        
        // Работа с системами вынесена в SceneSystem модули
    }
}
