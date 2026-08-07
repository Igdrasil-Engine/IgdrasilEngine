namespace IgdrasilEngine.Engine.Graphics;
/// <summary>
/// Базовый класс для задач загрузки графических ресурсов
/// </summary>
public abstract class GraphicsLoadingTask
{
    /// <summary>
    /// Статус загрузки ресурса
    /// </summary>
    public bool Loaded { get; private set; }

    /// <summary>
    /// Запускает задачу загрузки ресурса
    /// </summary>
    public void Load()
    {
        if (Loaded) return;
        OnLoad();
        Loaded = true;
    }
    /// <summary>
    /// Запускает задачу выгрузки ресурса
    /// </summary>
    public void Unload()
    {
        if (!Loaded) return;
        Loaded = false;
        OnUnload();
    }
    /// <summary>
    /// Логика загрузки ресурса
    /// </summary>
    protected abstract void OnLoad();
    /// <summary>
    /// Логика выгрузки ресурса
    /// </summary>
    protected abstract void OnUnload();
}