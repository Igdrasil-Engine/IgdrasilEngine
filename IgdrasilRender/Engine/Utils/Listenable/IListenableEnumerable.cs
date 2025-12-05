namespace IgdrasilEngine.Engine.Utils.Listenable;

public interface IListenableEnumerable<T> : IEnumerable<T>
{
    public void AddOnChangedListener(Action listener);
    public void RemoveOnChangedListener(Action listener);
}