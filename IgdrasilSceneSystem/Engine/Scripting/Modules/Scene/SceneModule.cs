using System;
using System.Linq;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Scripting;
using ECSSystem = IgdrasilEngine.Engine.ECS.System;

namespace IgdrasilEngine.Engine.Scripting.Modules.SceneManagement;

/// <summary>
/// Модуль интеграции SceneManager для скриптов. Работает с текущей сценой
/// (загрузка/выгрузка, получение сущностей и систем).
/// </summary>
/// <typeparam name="T">Тип интерфейса модуля</typeparam>
public class SceneModule<T> : Module<T> where T : IModuleInterface
{
    public override string Name => "scene";
    public override string Description => "Scene management integration";
    public override int InitializationOrder => 20;

    public override void Initialize(T moduleInterface)
    {
        moduleInterface.RegisterClass("Scene", typeof(Scene));

        moduleInterface.RegisterFunction("getCurrentScene", () => RequireScene());
        moduleInterface.RegisterFunction("getSceneName", () => SceneManager.CurrentName ?? "no-scene");

        moduleInterface.RegisterFunction("loadScene", (string name) => SceneManager.Load(name));
        moduleInterface.RegisterFunction("loadSceneCopy", (string name) => SceneManager.LoadCopy(name));
        moduleInterface.RegisterFunction("loadSceneAsync", (string name, bool autoSwap) => SceneManager.LoadAsync(name, autoSwap));
        moduleInterface.RegisterFunction("unloadScene", () => { SceneManager.Unload(); return true; });

        // === Работа с сущностями сцены ===
        moduleInterface.RegisterFunction("getSceneEntities", () => RequireScene().Entities.ToArray());
        moduleInterface.RegisterFunction("getActiveSceneEntities", () => RequireScene().Entities.Where(e => e.IsActive).ToArray());
        moduleInterface.RegisterFunction("findSceneEntity", (string name) => RequireScene().Entities.FirstOrDefault(e => e.Name == name));
        moduleInterface.RegisterFunction("findSceneEntities", (string pattern) => RequireScene().Entities.Where(e => e.Name != null && e.Name.Contains(pattern)).ToArray());

        moduleInterface.RegisterFunction("createSceneEntity", (string name) =>
        {
            var scene = RequireScene();
            var entity = new Entity { Name = name };
            scene.Entities.Add(entity);
            return entity;
        });

        moduleInterface.RegisterFunction("addEntityToScene", (Entity entity) =>
        {
            var scene = RequireScene();
            if (!scene.Entities.Contains(entity)) scene.Entities.Add(entity);
            return entity;
        });

        moduleInterface.RegisterFunction("removeEntityFromScene", (Entity entity) =>
        {
            var scene = SceneManager.Current;
            return scene != null && scene.Entities.Remove(entity);
        });

        // === Работа с системами сцены ===
        moduleInterface.RegisterFunction("getSceneSystems", () => RequireScene().Systems.ToArray());
        moduleInterface.RegisterFunction("getActiveSceneSystems", () => RequireScene().Systems.Where(s => s != null && s.IsActive).ToArray());

        moduleInterface.RegisterFunction("addSystemToScene", (ECSSystem system) =>
        {
            var scene = RequireScene();
            if (!scene.Systems.Contains(system)) scene.Systems.Add(system);
            return system;
        });

        moduleInterface.RegisterFunction("removeSystemFromScene", (ECSSystem system) =>
        {
            var scene = SceneManager.Current;
            return scene != null && scene.Systems.Remove(system);
        });
    }

    private static Scene RequireScene()
    {
        return SceneManager.Current ?? throw new InvalidOperationException("No scene loaded");
    }
}
