
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Runtime.Task;
using IgdrasilLogging.Engine.Logging;

namespace IgdrasilEngine.Engine.SceneManagement;

public static class SceneManager
{
    private static ILogger? _logger;
    public static Scene? Current { get; private set; }
    public static string? CurrentName { get; private set; }
    private static readonly Dictionary<string, Scene> Scenes = new();
    private static readonly AssetBundle CopyBuffer = [];
    public static Dictionary<string, string> ScenePaths = [];
    private static TimeSpan _sceneLoadingTimeout = TimeSpan.FromSeconds(10);

    public static void Initialize(
        Dictionary<string, string>? scenesPaths = null, 
        TimeSpan? sceneLoadingTimeout = null
    ) {
        if (Igdrasil.Window == null)
            throw new NullReferenceException("Engine not initialized!");
        Igdrasil.Window.OnRender += Render;
        Igdrasil.OnUpdate += delta => Current?.Update(delta);
        Igdrasil.OnClose += Clear;
        _logger = Igdrasil.GetLogger("Scene Manager");
        if (scenesPaths != null) ScenePaths = scenesPaths;
        if (sceneLoadingTimeout.HasValue) _sceneLoadingTimeout = sceneLoadingTimeout.Value;
    }

    private static void Render(IRenderContext context, float delta)
    {
        var scene = Current;
        if (scene is null) return;
        foreach (var camera in scene.Cameras)
        {
            var transform = camera.GetComponent<Transform>();
            if (transform == null) return;
            foreach (var state in camera.GetComponents<Camera>())
            {
                context.ClearColor(state.BackgroundColor);
                var viewport = state.Viewport;
                if (viewport == null) return;
                state.Texture?.Bind();
                viewport.Transform = transform.ToMatrix();
                viewport.StartRender();
                scene.Render(viewport, delta);
            }
        }
    }


    public static Scene GetScene(string name) => Scenes[name];

    public static void Add(string name, Scene scene)
    {
        Scenes.Add(name, scene);
        _logger?.Info("Scene {0} added!", name);
    }
    public static bool Replace(string name, Scene scene)
    {
        if (!Scenes.ContainsKey(name)) return false;
        Scenes[name] = scene;
        _logger?.Info("Scene {0} replaced!", name);
        return true;
    }
    public static void Remove(string name) 
    {
        if (!Scenes.TryGetValue(name, out var scene)) return;
        if (Equals(scene, Current)) Unload();
        Scenes.Remove(name);
        _logger?.Info("Scene {0} removed!", name);
    }
    
    [Obsolete("Id of scenes change based on load order! In dynamic resource loading ALL scenes loads on demand by NAME!")]
    public static bool Load(int id)
    {
        id++;
        if (Scenes.Count < id) return false;
        Scene? scene = null;
        string? name = null;
        foreach (var pair in Scenes)
        {
            name = pair.Key;
            scene = pair.Value;
            id--;
            if (id == 0) break;
        }
        
        if (scene == null || name == null) return false;
        if (Equals(scene, Current)) return false;
        Load(scene, name);
        return true;
    }
    [Obsolete("Id of scenes change based on load order! In dynamic resource loading ALL scenes loads on demand by NAME!")]
    public static bool LoadCopy(int id)
    {
        id++;
        if (Scenes.Count < id) return false;
        Scene? scene = null;
        string? name = null;
        foreach (var pair in Scenes)
        {
            name = pair.Key;
            scene = pair.Value;
            id--;
            if (id == 0) break;
        }
        
        if (scene == null) return false;
        if (Equals(scene, Current)) return false;
        LoadCopy(scene, name);
        return true;
    }

    public static SceneLoadingStatus? LoadAsync(string name, bool autoSwapScene = true)
    {
        var status = new SceneLoadingStatus(autoSwapScene);
        if (!Scenes.TryGetValue(name, out var scene))
        {
            if (!ScenePaths.TryGetValue(name, out var path)) return null;
            Igdrasil.AssetManager.RequestAsset<Scene>(path, requestedScene =>
            {
                Add(name, requestedScene);
                status.CompleteSceneLoading(() => Load(requestedScene, name));
            });
            return status;
        }
        if (Equals(scene, Current)) return null;
        status.CompleteSceneLoading(() => Load(scene, name));
        return status;
    }
    public static bool Load(string name)
    {
        if (!Scenes.TryGetValue(name, out var scene))
        {
            if (!ScenePaths.TryGetValue(name, out var path)) return false;
            Igdrasil.AssetManager.RequestAsset<Scene>(path, requestedScene => Add(name, requestedScene));
            if (!Igdrasil.AssetManager.WaitRequests(_sceneLoadingTimeout))
                throw new SceneLoadingException($"Scene {name} could not be loaded!");
            scene = Scenes[name];
        }

        if (Equals(scene, Current)) return false;
        Load(scene, name);
        return true;
    }
    public static bool LoadCopy(string name)
    {
        if (!Scenes.TryGetValue(name, out var scene))
        {
            if (!ScenePaths.TryGetValue(name, out var path)) return false;
            Igdrasil.AssetManager.RequestAsset<Scene>(path, requestedScene => Add(name, requestedScene));
            if (!Igdrasil.AssetManager.WaitRequests(_sceneLoadingTimeout))
                throw new SceneLoadingException($"Scene {name} could not be loaded!");
            scene = Scenes[name];
        }
        if (Equals(scene, Current)) return false;
        LoadCopy(scene, name);
        return true;
    }
    
    public static SceneLoadingStatus? LoadCopyAsync(string name, bool autoSwapScene = true)
    {
        var status = new SceneLoadingStatus(autoSwapScene);
        if (!Scenes.TryGetValue(name, out var scene))
        {
            if (!ScenePaths.TryGetValue(name, out var path)) return null;
            Igdrasil.AssetManager.RequestAsset<Scene>(path, requestedScene =>
            {
                Add(name, requestedScene);
                status.CompleteSceneLoading(() => LoadCopy(requestedScene, name));
            });
            return status;
        }
        if (Equals(scene, Current)) return null;
        status.CompleteSceneLoading(() => LoadCopy(scene, name));
        return status;
    }
    
    private static void Load(Scene scene, string name)
    {
        Unload();
        Current = scene;
        CurrentName = name;
        OnSceneLoaded?.Invoke(Current);
        Current.Start();
        TaskManager.WaitAll();
        TaskManager.RenderUpdate();
        _logger?.Info("Scene {0} loaded!", name);
    }
    private static void LoadCopy(Scene scene, string name)
    {
        Unload();
        
        CopyBuffer.Serialize(scene);
        Current = (Scene) CopyBuffer.Deserialize(scene.GUID);
        CurrentName = name;
        CopyBuffer.Clear();
        
        OnSceneLoaded?.Invoke(Current);
        Current.Start();
        _logger?.Info("Copy of scene {0} loaded!", name);
    }
    public static void Unload()
    {
        if (Current == null) return;
        OnSceneUnloaded?.Invoke(Current);
        Current.End();
        TaskManager.WaitAll();
        TaskManager.RenderUpdate();
        Current = null;
        _logger?.Info("Scene {0} unloaded!", CurrentName ?? "unnamed");
        CurrentName = null;
    }

    public static void Clear()
    {
        Unload();
        Scenes.Clear();
    }
    
    public static event Action<Scene>? OnSceneLoaded;
    public static event Action<Scene>? OnSceneUnloaded;
}
