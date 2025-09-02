using System.Text;

namespace IgdrasilEngine.Engine.Runtime.ResourceManagement;

public class DynamicAssetManager : IAssetManager
{
    private readonly Dictionary<string, List<Action>> _requestCallbacks = new();
    private readonly Dictionary<string, WeakReference<object?>> _assetCache = new();
    
    public IReadOnlyCollection<string> RequestedAssets => _requestCallbacks.Keys;
    
    public void LoadAsset<T>(string path, T asset)
    {
        _assetCache[path] = new WeakReference<object?>(asset);
        if (_requestCallbacks.Remove(path, out var callbacks))
            callbacks.ForEach(callback => callback());
    }
    public void RequestAsset<T>(string path, Action<T> callback)
    {
        if (TryGetValue(path, callback)) return;
        if (!_requestCallbacks.TryGetValue(path, out var callbacks))
            _requestCallbacks[path] = callbacks = [];
        callbacks.Add(() => TryGetValue(path, callback));
    }

    public void Clear() => _assetCache.Clear();
    public void WaitRequests()
    {
        while (_requestCallbacks.Count > 0)
            Thread.Sleep(10);
    }

    public bool WaitRequests(TimeSpan timeout)
    {
        var waitTime = DateTime.Now.Add(timeout);
        while (_requestCallbacks.Count > 0 && DateTime.Now < waitTime)
            Thread.Sleep(10);
        return DateTime.Now < waitTime;
    }

    public void CreateExceptionDump(StringBuilder builder)
    {
        builder.AppendLine("## Requested:");
        foreach (var (path, obj) in _requestCallbacks)
            builder.AppendLine($"- {path}: {obj.Count}");
        builder.AppendLine("## Cached Assets:");
        foreach (var (path, obj) in _assetCache)
            if (obj.TryGetTarget(out var value))
                builder.AppendLine($"- {path}: {value.GetType().Name}");
    }

    private bool TryGetValue<T>(string path, Action<T> callback)
    {
        if (!_assetCache.TryGetValue(path, out var reference)) return false;
        if (!reference.TryGetTarget(out var value)) return false;
        if (value is not T asset) return false;
        callback(asset);
        return true;
    }
}