namespace IgdrasilEngine.Engine;

public interface IPointable<T> where T : unmanaged
{
    public T GetPointer();
}