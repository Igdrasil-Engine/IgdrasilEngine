using System.Text;

using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shaders;

namespace IgdrasilEngine.Engine.Runtime.ResourceManagement;
/// <summary>
/// Статический менеджер ассетов, который хранит загруженные ассеты в памяти
/// </summary>
public class StaticAssetManager : IAssetManager
{
    /// <summary>
    /// Коллекция запрошенных ассетов
    /// </summary>
    private readonly Dictionary<string, List<Action>> _requestCallbacks = [];
    /// <summary>
    /// Кэш загруженных ассетов
    /// </summary>
    private readonly Dictionary<string, object?> _assetCache = [];
    /// <summary>
    /// Коллекция запрошенных ассетов
    /// </summary>
    public IReadOnlyCollection<string> RequestedAssets => _requestCallbacks.Keys;
    /// <summary>
    /// Загружает ассет по указанному пути
    /// </summary>
    /// <typeparam name="T">Тип ассета</typeparam>
    /// <param name="path">Путь к ассету</param>
    /// <param name="asset">Ассет для загрузки</param>
    public void LoadAsset<T>(string path, T asset)
    {
        _assetCache[path] = asset;
        if (asset is IShaderDefinitionSource definition)
            ShaderDefinitionRegistry.Register(definition);
        if (_requestCallbacks.Remove(path, out var callbacks))
            callbacks.ForEach(callback => callback());
    }
    /// <summary>
    /// Запрашивает ассет по указанному пути
    /// </summary>
    /// <typeparam name="T">Тип ассета</typeparam>
    /// <param name="path"></param>
    /// <param name="callback"></param>
    public void RequestAsset<T>(string path, Action<T> callback)
    {
        if (TryGetValue(path, callback)) return;
        if (!_requestCallbacks.TryGetValue(path, out var callbacks))
            _requestCallbacks[path] = callbacks = [];
        callbacks.Add(() => TryGetValue(path, callback));
    }
    /// <summary>
    /// Очищает кэш ассетов
    /// </summary>
    public void Clear()
    {
        _assetCache.Clear();
        ShaderDefinitionRegistry.Clear();
    }
    /// <summary>
    /// Ожидает завершения всех запросов ассетов
    /// </summary>
    public void WaitRequests()
    {
        while (_requestCallbacks.Count > 0)
            Thread.Sleep(10);
    }
    /// <summary>
    /// Ожидает завершения всех запросов ассетов с таймаутом
    /// </summary>
    /// <param name="timeout">Время ожидания</param>
    /// <returns>Возвращает true, если все запросы завершены до истечения таймаута, иначе false</returns>
    public bool WaitRequests(TimeSpan timeout)
    {
        var waitTime = DateTime.Now.Add(timeout);
        while (_requestCallbacks.Count > 0 && DateTime.Now < waitTime)
            Thread.Sleep(10);
        return DateTime.Now < waitTime;
    }
    /// <summary>
    /// Создает дамп исключений в StringBuilder
    /// </summary>
    /// <param name="builder">StringBuilder для записи дампа</param>
    public void CreateExceptionDump(StringBuilder builder)
    {
        builder.AppendLine("## Requested:");
        foreach (var (path, obj) in _requestCallbacks)
            builder.AppendLine($"- {path}: {obj.Count}");
        builder.AppendLine("## Cached Assets:");
        foreach (var (path, obj) in _assetCache)
            builder.AppendLine($"- {path}: {obj?.GetType().Name}");
    }
    /// <summary>
    /// Пытается получить значение из кэша ассетов
    /// </summary>
    /// <typeparam name="T">Тип ассета</typeparam>
    /// <param name="path">Путь к ассету</param>
    /// <param name="callback">Действие, вызываемое при успешном получении ассета</param>
    /// <returns>Возвращает true, если ассет найден и callback вызван, иначе false</returns>
    private bool TryGetValue<T>(string path, Action<T> callback)
    {
        if (!_assetCache.TryGetValue(path, out var value)) return false;
        if (value is not T asset) return false;
        callback(asset);
        return true;
    }
}
