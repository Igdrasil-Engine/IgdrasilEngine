namespace IgdrasilEngine.Engine.Core.Events;

public interface IGameEvent<in T>
{
    public void AddListener(T action);
    public void RemoveListener(T action);
}