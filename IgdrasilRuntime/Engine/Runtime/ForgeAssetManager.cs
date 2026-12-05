using System.Text;
using IgdrasilEngine.Engine.Runtime.ResourceManagement;

namespace IgdrasilEngine.Engine.Runtime;

/// <summary>Thread-safe-free in-memory asset manager for the single-threaded Forge application host.</summary>
internal sealed class ForgeAssetManager : IAssetManager
{
    private readonly Dictionary<string, List<Action>> _requests = [];
    private readonly Dictionary<string, object?> _assets = [];

    /// <inheritdoc />
    public IReadOnlyCollection<string> RequestedAssets => _requests.Keys;

    /// <inheritdoc />
    public void LoadAsset<T>(string path, T asset)
    {
        _assets[path] = asset;
        if (!_requests.Remove(path, out var callbacks)) return;
        foreach (var callback in callbacks) callback();
    }

    /// <inheritdoc />
    public void RequestAsset<T>(string path, Action<T> callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        if (TryGet(path, callback)) return;
        if (!_requests.TryGetValue(path, out var callbacks)) _requests[path] = callbacks = [];
        callbacks.Add(() => TryGet(path, callback));
    }

    /// <inheritdoc />
    public void Clear() { _requests.Clear(); _assets.Clear(); }

    /// <inheritdoc />
    public void WaitRequests() { while (_requests.Count > 0) Thread.Sleep(10); }

    /// <inheritdoc />
    public bool WaitRequests(TimeSpan timeout)
    {
        var until = DateTime.UtcNow + timeout;
        while (_requests.Count > 0 && DateTime.UtcNow < until) Thread.Sleep(10);
        return _requests.Count == 0;
    }

    /// <inheritdoc />
    public void CreateExceptionDump(StringBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.AppendLine("## Requested:");
        foreach (var (path, callbacks) in _requests) builder.AppendLine($"- {path}: {callbacks.Count}");
        builder.AppendLine("## Cached Assets:");
        foreach (var (path, asset) in _assets) builder.AppendLine($"- {path}: {asset?.GetType().Name}");
    }

    private bool TryGet<T>(string path, Action<T> callback)
    {
        if (!_assets.TryGetValue(path, out var value) || value is not T asset) return false;
        callback(asset);
        return true;
    }
}
