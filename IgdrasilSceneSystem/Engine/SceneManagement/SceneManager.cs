
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.Runtime.Task;
using IgdrasilLogging.Engine.Logging;

namespace IgdrasilEngine.Engine.SceneManagement;
/// <summary>
/// Менеджер сцен
/// </summary>
public static class SceneManager
{
    /// <summary>
    /// Логгер менеджера сцен
    /// </summary>
    private static ILogger? _logger;
    /// <summary>
    /// Текущая сцена
    /// </summary>
    public static Scene? Current { get; private set; }
    /// <summary>
    /// Имя текущей сцены
    /// </summary>
    public static string? CurrentName { get; private set; }
    /// <summary>
    /// Все доступные сцены
    /// </summary>
    private static readonly Dictionary<string, Scene> Scenes = new();
    /// <summary>
    /// Буфер для копирования сцен
    /// </summary>
    private static readonly AssetBundle CopyBuffer = [];
    /// <summary>
    /// Пути к сценам по именам
    /// </summary>
    public static Dictionary<string, string> ScenePaths = [];
    /// <summary>
    /// Таймаут ожидания загрузки сцены
    /// </summary>
    private static TimeSpan _sceneLoadingTimeout = TimeSpan.FromSeconds(10);
    private static Func<ECS.System, bool>? _systemFilter;
    private static Action<string, Action<Scene>>? _requestScene;
    private static Func<TimeSpan, bool>? _waitForAssetRequests;
    /// <summary>
    /// Инициализация менеджера сцен
    /// </summary>
    /// <param name="scenesPaths">Пути к сценам по именам</param>
    /// <param name="sceneLoadingTimeout">Таймаут ожидания загрузки сцены</param>
    /// <exception cref="NullReferenceException"> </exception>
    public static void Initialize(
        Dictionary<string, string>? scenesPaths = null, 
        TimeSpan? sceneLoadingTimeout = null,
        Func<ECS.System, bool>? systemFilter = null,
        Func<string, ILogger>? loggerFactory = null,
        Action<string, Action<Scene>>? requestScene = null,
        Func<TimeSpan, bool>? waitForAssetRequests = null
    ) {
        if (Current is not null) throw new InvalidOperationException("Unload the current scene before reconfiguring scene execution.");
        _logger = loggerFactory?.Invoke("Scene Manager");
        _systemFilter = systemFilter;
        _requestScene = requestScene;
        _waitForAssetRequests = waitForAssetRequests;
        if (scenesPaths != null) ScenePaths = scenesPaths;
        if (sceneLoadingTimeout.HasValue) _sceneLoadingTimeout = sceneLoadingTimeout.Value;
    }

    /// <summary>Unloads scenes and resets host-provided services.</summary>
    public static void Shutdown()
    {
        try { Clear(); }
        finally
        {
            _systemFilter = null;
            _requestScene = null;
            _waitForAssetRequests = null;
            _logger = null;
        }
    }

    /// <summary>
    /// Получить сцену по имени
    /// </summary>
    /// <param name="name">Имя сцены</param>
    /// <returns>Сцена</returns>
    public static Scene GetScene(string name) => Scenes[name];
    /// <summary>
    /// Добавить сцену в менеджер
    /// </summary>
    /// <param name="name">Имя сцены</param>
    /// <param name="scene">Сцена</param>
    public static void Add(string name, Scene scene)
    {
        Scenes.Add(name, scene);
        _logger?.Info("Scene {0} added!", name);
    }
    /// <summary>
    /// Заменить сцену в менеджере
    /// </summary>
    /// <param name="name">Имя сцены</param>
    /// <param name="scene">Сцена</param>
    /// <returns>Успешность замены</returns>
    public static bool Replace(string name, Scene scene)
    {
        if (!Scenes.ContainsKey(name)) return false;
        Scenes[name] = scene;
        _logger?.Info("Scene {0} replaced!", name);
        return true;
    }
    /// <summary>
    /// Удалить сцену из менеджера
    /// </summary>
    /// <param name="name">Имя сцены</param>
    public static void Remove(string name) 
    {
        if (!Scenes.TryGetValue(name, out var scene)) return;
        if (Equals(scene, Current)) Unload();
        Scenes.Remove(name);
        _logger?.Info("Scene {0} removed!", name);
    }
    /// <summary>
    /// Загрузить сцену по её идентификатору
    /// </summary>
    /// <param name="id">Идентификатор сцены</param>
    /// <returns>Успешность загрузки</returns>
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
    /// <summary>
    /// Загрузить копию сцены по её идентификатору
    /// </summary>
    /// <param name="id">Идентификатор сцены</param>
    /// <returns>Успешность загрузки</returns>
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
    /// <summary>
    /// Асинхронная загрузка сцены по имени
    /// </summary>
    /// <param name="name">Имя сцены</param>
    /// <param name="autoSwapScene">Автоматическая замена сцены после загрузки</param>
    /// <returns>Статус загрузки сцены</returns>
    public static SceneLoadingStatus? LoadAsync(string name, bool autoSwapScene = true)
    {
        var status = new SceneLoadingStatus(autoSwapScene);
        if (!Scenes.TryGetValue(name, out var scene))
        {
            if (!ScenePaths.TryGetValue(name, out var path)) return null;
            RequestScene(path, requestedScene =>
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
    /// <summary>
    /// Загрузить сцену по имени
    /// </summary>
    /// <param name="name">Имя сцены</param>
    /// <returns>Успешность загрузки</returns>
    /// <exception cref="SceneLoadingException">Загрузка сцены не удалась</exception>
    public static bool Load(string name)
    {
        if (!Scenes.TryGetValue(name, out var scene))
        {
            if (!ScenePaths.TryGetValue(name, out var path)) return false;
            RequestScene(path, requestedScene => Add(name, requestedScene));
            if (!WaitForAssetRequests(_sceneLoadingTimeout))
                throw new SceneLoadingException($"Scene {name} could not be loaded!");
            scene = Scenes[name];
        }

        if (Equals(scene, Current)) return false;
        Load(scene, name);
        return true;
    }
    /// <summary>
    /// Загрузить копию сцены по имени
    /// </summary>
    /// <param name="name">Имя сцены</param>
    /// <returns>Успешность загрузки</returns>
    /// <exception cref="SceneLoadingException">Загрузка сцены не удалась</exception>
    public static bool LoadCopy(string name)
    {
        if (!Scenes.TryGetValue(name, out var scene))
        {
            if (!ScenePaths.TryGetValue(name, out var path)) return false;
            RequestScene(path, requestedScene => Add(name, requestedScene));
            if (!WaitForAssetRequests(_sceneLoadingTimeout))
                throw new SceneLoadingException($"Scene {name} could not be loaded!");
            scene = Scenes[name];
        }
        if (Equals(scene, Current)) return false;
        LoadCopy(scene, name);
        return true;
    }
    /// <summary>
    /// Асинхронная загрузка копии сцены по имени
    /// </summary>
    /// <param name="name">Имя сцены</param>
    /// <param name="autoSwapScene">Автоматическая замена сцены после загрузки</param>
    /// <returns>Статус загрузки сцены</returns>
    public static SceneLoadingStatus? LoadCopyAsync(string name, bool autoSwapScene = true)
    {
        var status = new SceneLoadingStatus(autoSwapScene);
        if (!Scenes.TryGetValue(name, out var scene))
        {
            if (!ScenePaths.TryGetValue(name, out var path)) return null;
            RequestScene(path, requestedScene =>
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
    /// <summary>
    /// Загрузить сцену
    /// </summary>
    /// <param name="scene">Сцена</param>
    /// <param name="name">Имя сцены</param>
    private static void Load(Scene scene, string name)
    {
        Unload();
        Current = scene;
        CurrentName = name;
        OnSceneLoaded?.Invoke(Current);
        Current.Start(_systemFilter);
        TaskManager.WaitAll();
        TaskManager.RenderUpdate();
        _logger?.Info("Scene {0} loaded!", name);
    }
    /// <summary>
    /// Загрузить копию сцены
    /// </summary>
    /// <param name="scene">Сцена</param>
    /// <param name="name">Имя сцены</param>
    private static void LoadCopy(Scene scene, string name)
    {
        Unload();
        
        CopyBuffer.Serialize(scene);
        Current = (Scene) CopyBuffer.Deserialize(scene.GUID);
        CurrentName = name;
        CopyBuffer.Clear();
        
        OnSceneLoaded?.Invoke(Current);
        Current.Start(_systemFilter);
        _logger?.Info("Copy of scene {0} loaded!", name);
    }
    /// <summary>
    /// Выгрузить текущую сцену
    /// </summary>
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
    /// <summary>
    /// Очистить менеджер сцен
    /// </summary>
    public static void Clear()
    {
        Unload();
        Scenes.Clear();
    }

    private static void RequestScene(string path, Action<Scene> callback)
    {
        if (_requestScene is null)
            throw new InvalidOperationException("Scene loading requires an asset request service configured through SceneManager.Initialize.");
        _requestScene(path, callback);
    }

    private static bool WaitForAssetRequests(TimeSpan timeout)
    {
        if (_waitForAssetRequests is null)
            throw new InvalidOperationException("Scene loading requires an asset wait service configured through SceneManager.Initialize.");
        return _waitForAssetRequests(timeout);
    }
    /// <summary>
    /// Событие загрузки сцены
    /// </summary>
    public static event Action<Scene>? OnSceneLoaded;
    /// <summary>
    /// Событие выгрузки сцены
    /// </summary>
    public static event Action<Scene>? OnSceneUnloaded;
}
