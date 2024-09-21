namespace IgdrasilEngine.Engine.UI;

public class Event<T>
{
    private event Action<T>? Action;

    public void Add(Action<T> action)
    {
        Action += action;
    }
    public void Remove(Action<T> action)
    {
        Action -= action;
    }
    
    public void Invoke(T value)
    {
        Action?.Invoke(value);
    }
}