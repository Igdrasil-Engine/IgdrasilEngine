using IgdrasilEngine.Engine.SceneManagement;

namespace OmnioFramework;

public interface IAdditionalPackage : IDisposable
{
    public void Initialize();
    public void OnSceneLoad(Scene scene);
}