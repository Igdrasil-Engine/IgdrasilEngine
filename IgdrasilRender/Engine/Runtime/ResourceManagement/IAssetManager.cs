using System.Text;

namespace IgdrasilEngine.Engine.Runtime.ResourceManagement;

public interface IAssetManager
{
    public IReadOnlyCollection<string> RequestedAssets { get; }

    public void LoadAsset<T>(string path, T asset);

    public void RequestAsset<T>(string path, Action<T> callback);

    public void Update() {}
    public void Clear();
    public void WaitRequests();
    public bool WaitRequests(TimeSpan timeout);

    public void CreateExceptionDump(StringBuilder builder);
}