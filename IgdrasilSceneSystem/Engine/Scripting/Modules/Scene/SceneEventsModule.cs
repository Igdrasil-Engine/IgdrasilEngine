using IgdrasilEngine.Engine.SceneManagement;

namespace IgdrasilEngine.Engine.Scripting.Modules.Scene;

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
        moduleInterface.RegisterFunction("onSceneLoaded", (Action<SceneManagement.Scene> callback) =>
        {
            if (callback == null) throw new ArgumentNullException(nameof(callback));
            SceneManager.OnSceneLoaded += callback;
            return callback;
        });

        moduleInterface.RegisterFunction("offSceneLoaded", (Action<SceneManagement.Scene> callback) =>
        {
            if (callback == null) throw new ArgumentNullException(nameof(callback));
            SceneManager.OnSceneLoaded -= callback;
            return true;
        });

        moduleInterface.RegisterFunction("onSceneUnloaded", (Action<SceneManagement.Scene> callback) =>
        {
            if (callback == null) throw new ArgumentNullException(nameof(callback));
            SceneManager.OnSceneUnloaded += callback;
            return callback;
        });

        moduleInterface.RegisterFunction("offSceneUnloaded", (Action<SceneManagement.Scene> callback) =>
        {
            if (callback == null) throw new ArgumentNullException(nameof(callback));
            SceneManager.OnSceneUnloaded -= callback;
            return true;
        });
    }
}
