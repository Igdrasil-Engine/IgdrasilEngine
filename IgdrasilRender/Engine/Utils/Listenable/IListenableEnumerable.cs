namespace IgdrasilEngine.Engine.Utils.Listenable;

/// <summary>
/// Интерфейс для перечислимых коллекций, которые могут уведомлять об изменениях.
/// </summary>
/// <typeparam name="T">Тип элементов.</typeparam>
public interface IListenableEnumerable<T> : IEnumerable<T>
{
    /// <summary>
    /// Добавляет слушателя, который будет вызван при изменении коллекции.
    /// </summary>
    /// <param name="listener">Делегат, вызываемый при изменении коллекции.</param>
    public void AddOnChangedListener(Action<T> listener);
    /// <summary>
    /// Добавляет слушателя, который будет вызван при изменении коллекции.
    /// </summary>
    /// <param name="listener">Делегат, вызываемый при изменении коллекции.</param>
    public void AddOnChangedListener(Action listener);
    /// <summary>
    /// Удаляет слушателя, который был добавлен ранее.
    /// </summary>
    /// <param name="listener">Делегат, который нужно удалить.</param>
    public void RemoveOnChangedListener(Action<T> listener);
    /// <summary>
    /// Удаляет слушателя, который был добавлен ранее.
    /// </summary>
    /// <param name="listener">Делегат, который нужно удалить.</param>
    public void RemoveOnChangedListener(Action listener);
}