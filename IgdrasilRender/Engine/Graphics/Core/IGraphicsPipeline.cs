namespace IgdrasilEngine.Engine.Graphics.Core;
/// <summary>
/// Интерфейс графического пайплайна
/// </summary>
public interface IGraphicsPipeline
{
    /// <summary>
    /// Графический контекст, связанный с этим пайплайном
    /// </summary>
    public IRenderContext Context { get; }
    /// <summary>
    /// Вызывается при загрузке окна
    /// </summary>
    /// <param name="window">Окно игры</param>
    public void OnLoad(GameWindow window);
    /// <summary>
    /// Вызывается завершении работы графического пайплайна
    /// </summary>
    public void Cleanup();
    /// <summary>
    /// Вызывается при инициализации графического пайплайна
    /// </summary>
    /// <param name="options">Опции окна</param>
    void OnInit(ref Silk.NET.Windowing.WindowOptions options);
}