namespace IgdrasilEngine.Engine.ECS.Events;

public class Event : GameObject
{
    private Action? _action;
    
    public void Invoke() => _action?.Invoke();

    public static Event operator+(Event e, Action? action)
    {
        e._action += action;
        return e;
    }
}

public class Event<T0> : GameObject
{
    private Action<T0>? _action;
    
    public void Invoke(T0 value) => 
        _action?.Invoke(value);

    public static Event<T0> operator+(Event<T0> e, Action? action)
    {
        e._action += _ => action?.Invoke();
        return e;
    }
    public static Event<T0> operator+(Event<T0> e, Action<T0>? action)
    {
        e._action += action;
        return e;
    }
    public static Event<T0> operator-(Event<T0> e, Action<T0>? action)
    {
        e._action -= action;
        return e;
    }
}

public class Event<T0, T1> : GameObject
{
    private Action<T0, T1>? _action;
    
    public void Invoke(T0 value0, T1 value1) => 
        _action?.Invoke(value0, value1);

    
    public static Event<T0, T1> operator+(Event<T0, T1> e, Action? action)
    {
        e._action += (_, _) => action?.Invoke();
        return e;
    }
    public static Event<T0, T1> operator+(Event<T0, T1> e, Action<T0>? action)
    {
        e._action += (v0, _) => action?.Invoke(v0);
        return e;
    }
    public static Event<T0, T1> operator+(Event<T0, T1> e, Action<T0, T1>? action)
    {
        e._action += action;
        return e;
    }
    public static Event<T0, T1> operator-(Event<T0, T1> e, Action<T0, T1>? action)
    {
        e._action -= action;
        return e;
    }
}

public class Event<T0, T1, T2> : GameObject
{
    private Action<T0, T1, T2>? _action;
    
    public void Invoke(T0 value0, T1 value1, T2 value2) => 
        _action?.Invoke(value0, value1, value2);
    
    public static Event<T0, T1, T2> operator+(Event<T0, T1, T2> e, Action? action)
    {
        e._action += (_, _, _) => action?.Invoke();
        return e;
    }
    public static Event<T0, T1, T2> operator+(Event<T0, T1, T2> e, Action<T0>? action)
    {
        e._action += (v0, _, _) => action?.Invoke(v0);
        return e;
    }
    public static Event<T0, T1, T2> operator+(Event<T0, T1, T2> e, Action<T0, T1>? action)
    {
        e._action += (v0, v1, _) => action?.Invoke(v0, v1);
        return e;
    }
    public static Event<T0, T1, T2> operator+(Event<T0, T1, T2> e, Action<T0, T1, T2>? action)
    {
        e._action += action;
        return e;
    }
    public static Event<T0, T1, T2> operator-(Event<T0, T1, T2> e, Action<T0, T1, T2>? action)
    {
        e._action -= action;
        return e;
    }
}