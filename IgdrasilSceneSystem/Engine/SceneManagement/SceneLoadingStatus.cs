namespace IgdrasilEngine.Engine.SceneManagement;
/// <summary>
/// Статус загрузки сцены
/// </summary>
public class SceneLoadingStatus
{
    /// <summary>
    /// Создает новый статус загрузки сцены
    /// </summary>
    /// <param name="autoSwapScene">Автоматически переключать сцену после загрузки</param>
    internal SceneLoadingStatus(bool autoSwapScene = true) {
        AutoSwapScene = autoSwapScene;
    }
    /// <summary>
    /// Автоматически переключать сцену после загрузки
    /// </summary>
    public bool AutoSwapScene { get; set; }
    /// <summary>
    /// Флаг, указывающий, загружается ли сцена в данный момент
    /// </summary>
    public bool IsLoading { get; private set; } = true;
    /// <summary>
    /// Завершает процесс загрузки сцены
    /// </summary>
    /// <param name="callback">Действие, выполняемое после завершения загрузки</param>
    internal void CompleteSceneLoading(Action callback)
    {
        IsLoading = false;
        if (AutoSwapScene) callback.Invoke();
        else _swapSceneAction = callback;
    }
    /// <summary>
    /// Действие для переключения сцены, если автоматическое переключение отключено
    /// </summary>
    private Action? _swapSceneAction;
    /// <summary>
    /// Переключает сцену, если автоматическое переключение отключено
    /// </summary>
    /// <returns>Возвращает true, если сцена была переключена, иначе false</returns>
    public bool SwapScene()
    {
        _swapSceneAction?.Invoke();
        return _swapSceneAction != null;
    }
    
}