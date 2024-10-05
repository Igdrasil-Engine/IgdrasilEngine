using IgdrasilEngine.Engine.SceneManagement;

namespace OmnioFramework;

public interface IAdditionalPackage : IDisposable
{
    public PackageInfo PackageInfo { get; set; }
    public void Initialize();
    public void OnSceneLoad(Scene scene);
}