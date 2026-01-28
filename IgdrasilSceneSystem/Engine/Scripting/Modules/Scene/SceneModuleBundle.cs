using System;
using IgdrasilEngine.Engine.Scripting;

namespace IgdrasilEngine.Engine.Scripting.Modules.SceneManagement;

/// <summary>
/// Convenience bundle to register scene modules (scene + events).
/// </summary>
public static class SceneModuleBundle
{
    public static void RegisterModules<TResult, T>(IScriptEngine<TResult, T> engine)
        where T : IModuleInterface
    {
        if (engine == null) throw new ArgumentNullException(nameof(engine));
        engine.RegisterModule(new SceneModule<T>());
        engine.RegisterModule(new SceneEventsModule<T>());
    }
}
