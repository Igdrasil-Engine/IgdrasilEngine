namespace IgdrasilEngine.Engine.SceneManagement;

public class SceneLoadingStatus
{
    internal SceneLoadingStatus(bool autoSwapScene = true) {
        AutoSwapScene = autoSwapScene;
    }
    public bool AutoSwapScene { get; set; }
    public bool IsLoading { get; private set; } = true;
    internal void CompleteSceneLoading(Action callback)
    {
        IsLoading = false;
        if (AutoSwapScene) callback.Invoke();
        else _swapSceneAction = callback;
    }
    private Action? _swapSceneAction;

    public bool SwapScene()
    {
        _swapSceneAction?.Invoke();
        return _swapSceneAction != null;
    }
    
}