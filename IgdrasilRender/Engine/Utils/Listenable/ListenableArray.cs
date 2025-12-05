using System.Collections;

namespace IgdrasilEngine.Engine.Utils.Listenable;

public class ListenableArray<T>(T[] array) : IListenableEnumerable<T>
{
    public ListenableArray() : this([]) {}

    private event Action? OnChanged;
    public T this[int index]
    {
        get => array[index];
        set
        {
            array[index] = value;
            OnChanged?.Invoke();
        }
    }

    public IEnumerator<T> GetEnumerator() => array.AsEnumerable().GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => array.GetEnumerator();

    public void AddOnChangedListener(Action listener) => OnChanged += listener;
    public void RemoveOnChangedListener(Action listener) => OnChanged -= listener;
}