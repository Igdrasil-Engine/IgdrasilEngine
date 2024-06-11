using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.IO;

namespace IgdrasilEngine.Engine.Events;

public class GameEvent : IGameEvent<GameAction>
{
    [SerializableField] [EditInInspector] private readonly List<GameAction> _actions = new();

    public void AddListener(GameAction action)
    {
        _actions.Add(action);
    }
    public void RemoveListener(GameAction action)
    {
        _actions.Remove(action);
    }
    
    public void Invoke()
    {
        foreach (var action in _actions)
            action.Invoke();
    }
}
public class GameEvent<T0> : GameEvent, IGameEvent<GameAction<T0>>
{
    [SerializableField] [EditInInspector] private readonly List<GameAction<T0>> _actionsT0 = new();
    
    public void AddListener(GameAction<T0> action)
    {
        _actionsT0.Add(action);
    }

    public void RemoveListener(GameAction<T0> action)
    {
        _actionsT0.Add(action);
    }
    
    public void Invoke(T0 t0)
    {
        base.Invoke();
        foreach (var action in _actionsT0)
            action.Invoke(t0);
    }
}
public class GameEvent<T0, T1> : GameEvent<T0>, IGameEvent<GameAction<T0, T1>>
{
    [SerializableField] [EditInInspector] private readonly List<GameAction<T0, T1>> _actionsT1 = new();
    
    public void AddListener(GameAction<T0, T1> action)
    {
        _actionsT1.Add(action);
    }

    public void RemoveListener(GameAction<T0, T1> action)
    {
        _actionsT1.Add(action);
    }
    
    public void Invoke(T0 t0, T1 t1)
    {
        base.Invoke(t0);
        foreach (var action in _actionsT1)
            action.Invoke(t0, t1);
    }
}
public class GameEvent<T0, T1, T2> : GameEvent<T0, T1>, IGameEvent<GameAction<T0, T1, T2>>
{
    [SerializableField] [EditInInspector] private readonly List<GameAction<T0, T1, T2>> _actionsT2 = new();
    
    public void AddListener(GameAction<T0, T1, T2> action)
    {
        _actionsT2.Add(action);
    }

    public void RemoveListener(GameAction<T0, T1, T2> action)
    {
        _actionsT2.Add(action);
    }
    
    public void Invoke(T0 t0, T1 t1, T2 t2)
    {
        base.Invoke(t0, t1);
        foreach (var action in _actionsT2)
            action.Invoke(t0, t1, t2);
    }
}
public class GameEvent<T0, T1, T2, T3> : GameEvent<T0, T1, T2>, IGameEvent<GameAction<T0, T1, T2, T3>>
{
    [SerializableField] [EditInInspector] private readonly List<GameAction<T0, T1, T2, T3>> _actionsT3 = new();
    
    public void AddListener(GameAction<T0, T1, T2, T3> action)
    {
        _actionsT3.Add(action);
    }

    public void RemoveListener(GameAction<T0, T1, T2, T3> action)
    {
        _actionsT3.Add(action);
    }
    
    public void Invoke(T0 t0, T1 t1, T2 t2, T3 t3)
    {
        base.Invoke(t0, t1, t2);
        foreach (var action in _actionsT3)
            action.Invoke(t0, t1, t2, t3);
    }
}

