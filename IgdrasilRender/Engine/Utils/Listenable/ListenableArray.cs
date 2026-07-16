using System.Collections;

namespace IgdrasilEngine.Engine.Utils.Listenable;

/// <summary>
/// Массив, поддерживающий уведомления об изменениях
/// </summary>
/// <typeparam name="T">Тип элементов массива.</typeparam>
/// <param name="array">Внутренний массив для хранения данных.</param>
public class ListenableArray<T>(T[] array) : IListenableEnumerable<T>
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="ListenableArray{T}"/> с пустым массивом.
    /// </summary>
    public ListenableArray() : this([]) {}

    /// <summary>
    /// Событие, вызываемое при изменении массива
    /// </summary>
    private event Action<T>? OnChanged;

    /// <summary>
    /// Событие, вызываемое при изменении массива
    /// </summary>
    private event Action? OnChangedNoValue;
    /// <summary>
    /// Получает знчение элемента массива по указанному индексу или устанавливает его.
    /// </summary>
    /// <param name="index">Индекс элемента массива.</param>
    /// <returns>Элемент массива по указанному индексу.</returns>
    public T this[int index]
    {
        get => array[index];
        set
        {
            array[index] = value;
            OnChanged?.Invoke(value);
            OnChangedNoValue?.Invoke();
        }
    }

    /// <summary>
    /// Возвращает перечислитель, который перебирает коллекцию.
    /// </summary>
    /// <returns>Перечислитель коллекции.</returns>
    public IEnumerator<T> GetEnumerator() => array.AsEnumerable().GetEnumerator();
    /// <summary>
    /// Возвращает перечислитель, который перебирает коллекцию.
    /// </summary>
    /// <returns>Перечислитель коллекции.</returns>
    IEnumerator IEnumerable.GetEnumerator() => array.GetEnumerator();
    
    /// <summary>
    /// Добавляет слушателя изменений массива
    /// </summary>
    /// <param name="listener">Слушатель изменений массива.</param>
    public void AddOnChangedListener(Action<T> listener) => OnChanged += listener;
    
    /// <summary>
    /// Добавляет слушателя изменений массива
    /// </summary>
    /// <param name="listener">Слушатель изменений массива.</param>

    public void AddOnChangedListener(Action listener) => OnChangedNoValue += listener;

    /// <summary>
    /// Удаляет слушателя изменений массива
    /// </summary>
    /// <param name="listener">Слушатель изменений массива.</param>
    public void RemoveOnChangedListener(Action<T> listener) => OnChanged -= listener;

    /// <summary>
    /// Удаляет слушателя изменений массива
    /// </summary>
    /// <param name="listener">Слушатель изменений массива.</param>

    public void RemoveOnChangedListener(Action listener) => OnChangedNoValue -= listener;
}