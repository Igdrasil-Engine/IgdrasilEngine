using System.Collections;

namespace IgdrasilEngine.Engine.Utils.Structures;
/// <summary>
/// Масштабируемый массив
/// </summary>
/// <typeparam name="T">Тип элементов массива</typeparam>
/// <param name="startBatch">Начальный размер массива</param>
/// <param name="scalingFactor">Коэффициент масштабирования при расширении массива</param>
public class ScalableArray<T>(int startBatch, float scalingFactor = 2) : IReadOnlyList<T>
{
    /// <summary>
    /// Коэффициент масштабирования массива
    /// </summary>
    public float ScalingFactor { get; } = scalingFactor;
    /// <summary>
    /// Буфер массива
    /// </summary>
    public T[] Buffer { get; private set; } = new T[startBatch];
    /// <summary>
    /// Количество элементов в массиве
    /// </summary>
    public int Count { get; private set; } = 0;
    /// <summary>
    /// Событие, вызываемое при изменении размера массива
    /// </summary>
    public event Action? OnResize;

    
    /// <summary>
    /// Метод для безопасного добавления элемента в массив
    /// </summary>
    /// <param name="item">Элемент для добавления</param>
    /// <returns>Успешность добавления</returns>
    public bool TryAdd(T item)
    {
        if (Count == Buffer.Length) return false;
        Buffer[Count] = item;
        Count++;
        return true;
    }
    /// <summary>
    /// Метод для безопасного добавления диапазона элементов в массив
    /// </summary>
    /// <param name="range">Диапазон элементов для добавления</param>
    /// <returns>Количество успешно добавленных элементов</returns>
    public int TryAddRange(IEnumerable<T> range) => range.Count(TryAdd);
    /// <summary>
    /// Метод для добавления элемента в массив с автоматическим расширением при необходимости
    /// </summary>
    /// <param name="item">Элемент для добавления</param>
    public void Add(T item)
    {
        if (TryAdd(item)) return;
        Expand();
        TryAdd(item);
    }
    /// <summary>
    /// Метод для добавления диапазона элементов в массив с автоматическим расширением при необходимости
    /// </summary>
    /// <param name="range">Диапазон элементов для добавления</param>
    public void AddRange(IEnumerable<T> range)
    {
        var count = range.Count();
        while (Count + count >= Buffer.Length) Expand();
        TryAddRange(range);
    }
    /// <summary>
    /// Метод для добавления заданного количества элементов, создаваемых с помощью генератора, с автоматическим расширением при необходимости
    /// </summary>
    /// <param name="count">Количество элементов для добавления</param>
    /// <param name="generator">Функция-генератор для создания элементов</param>
    public void FillAfter(int count, Func<T> generator)
    {
        while (Count + count >= Buffer.Length) Expand();
        for (var i = 0; i < count; i++) TryAdd(generator());
    }
    /// <summary>
    /// Метод для безопасного удаления элемента по индексу
    /// </summary>
    /// <param name="index">Индекс элемента для удаления</param>
    public void RemoveSafe(int index, int count = 1)
    {
        Count -= count;
        for (var i = index; i <= Count; i++) 
            Buffer[i] = Buffer[i + count];
    }
    /// <summary>
    /// Метод для быстрого удаления элемента по индексу без сохранения порядка
    /// </summary>
    /// <param name="index">Индекс элемента для удаления</param>
    public void RemoveFast(int index)
    {
        (Buffer[index], Buffer[Count]) = (Buffer[Count], Buffer[index]);
        Count--;
    }
    /// <summary>
    /// Метод для расширения массива
    /// </summary>
    public void Expand()
    {
        var newSize = (int)(Count * ScalingFactor);
        var old = Buffer;
        Buffer = new T[newSize];
        old.CopyTo(Buffer, 0);
        OnResize?.Invoke();
    }
    /// <summary>
    /// Метод для сжатия массива
    /// </summary>
    /// <returns>Успешность сжатия</returns>
    public bool Shrink()
    {
        var newSize = (int)(Count / ScalingFactor);
        if (Count > newSize) return false;
        var old = Buffer;
        Buffer = new T[newSize];
        Array.Copy(old, 0, Buffer, 0, Count);
        OnResize?.Invoke();
        return true;
    }
    public T this[int index]
    {
        get => index < Count ? Buffer[index] : throw new IndexOutOfRangeException();
        set {
            if (index < Count) Buffer[index] = value;
            else throw new IndexOutOfRangeException();
        }
    }

    public IEnumerable<T> Values => Buffer.AsSpan(0, Count).ToArray();
    public IEnumerator<T> GetEnumerator() => Values.Cast<T>().GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => Values.GetEnumerator();

    public void Clear()
    {
        Count = 0;
    }

}