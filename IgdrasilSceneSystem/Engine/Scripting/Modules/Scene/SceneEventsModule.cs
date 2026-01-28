using System;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Scripting;

namespace IgdrasilEngine.Engine.Scripting.Modules.SceneManagement;

/// <summary>
/// Сценовые события SceneManager для скриптов.
/// </summary>
/// <typeparam name="T">Тип интерфейса модуля</typeparam>
public class SceneEventsModule<T> : Module<T> where T : IModuleInterface
{
    public override string Name => "scene.events";
    public override string Description => "Scene events integration";
    public override int InitializationOrder => 21;

    public override void Initialize(T moduleInterface)
    {
        moduleInterface.RegisterFunction("onSceneLoaded", (Action<Scene> callback) =>
        {
            if (callback == null) throw new ArgumentNullException(nameof(callback));
            SceneManager.OnSceneLoaded += callback;
            return callback;
        });

        moduleInterface.RegisterFunction("offSceneLoaded", (Action<Scene> callback) =>
        {
            if (callback == null) throw new ArgumentNullException(nameof(callback));
            SceneManager.OnSceneLoaded -= callback;
            return true;
        });

        moduleInterface.RegisterFunction("onSceneUnloaded", (Action<Scene> callback) =>
        {
            if (callback == null) throw new ArgumentNullException(nameof(callback));
            SceneManager.OnSceneUnloaded += callback;
            return callback;
        });

        moduleInterface.RegisterFunction("offSceneUnloaded", (Action<Scene> callback) =>
        {
            if (callback == null) throw new ArgumentNullException(nameof(callback));
            SceneManager.OnSceneUnloaded -= callback;
            return true;
        });
    }
}
