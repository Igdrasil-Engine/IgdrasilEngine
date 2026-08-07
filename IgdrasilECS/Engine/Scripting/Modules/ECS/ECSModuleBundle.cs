using System.Reflection;
using IgdrasilEngine.Engine.Scripting;

namespace IgdrasilEngine.Engine.Scripting.Modules.ECS;

/// <summary>
/// Convenience bundle for registering all ECS scripting modules at once.
/// Automatically sets up ECS, Component Factory, and Events modules (scene-agnostic).
/// </summary>
public class ECSModuleBundle
{
    /// <summary>
    /// Registers all ECS modules in the scripting engine (scene-agnostic).
    /// Scene-related helpers live in SceneSystem modules.
    /// </summary>
    /// <typeparam name="TResult">Script engine result type</typeparam>
    /// <typeparam name="T">Module interface type</typeparam>
    /// <typeparam name="TScript">Script type</typeparam>
    /// <param name="engine">The scripting engine to register modules in</param>
    /// <param name="componentAssemblies">Assemblies containing component types for reflection</param>
    public static void RegisterModules<TResult, TScript, T>(
        IScriptEngine<TResult, TScript, T> engine, 
        params Assembly[] componentAssemblies) 
        where T : IModuleInterface
    {
        if (engine == null)
            throw new ArgumentNullException(nameof(engine));
        
        // Register main ECS module (entity/component management)
        engine.RegisterModule(new ECSModule<T>());
        
        // Register component factory module (dynamic creation and reflection)
        engine.RegisterModule(new ECSComponentFactoryModule<T>(componentAssemblies));
        
        // Register events module (entity/component events)
        engine.RegisterModule(new ECSEventsModule<T>());
    }
}
