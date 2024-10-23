using System.Reflection;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Runtime;

namespace IgdrasilEngine.Engine.ECS;

public class AbstractGameEvent : GameObject
{
    [SerializableField, ShowInInspector]
    private readonly List<EventAction> _events = [];

    protected void Invoke(params object?[]? values) => _events.ForEach(action => action.Invoke(values));
    protected void Add(GameObject host, MethodInfo info) => 
        _events.Add(new EventAction(host, info.Name, GetMethodArgumentsTypes(info)));
    protected void Remove(GameObject host, MethodInfo info) => 
        _events.RemoveAll(action => action.Equals(host, info.Name, GetMethodArgumentsTypes(info)));

    private static Type[] GetMethodArgumentsTypes(MethodInfo info) => 
        info.GetParameters().Select(parameterInfo => parameterInfo.ParameterType).ToArray();
    
    private class EventAction(GameObject host, string methodName, Type[]? types)
    {
        [SerializableField, ShowInInspector]
        private readonly GameObject _host = host;
        
        [SerializableField, ShowInInspector]
        private readonly string _methodName = methodName;
        
        [SerializableField, ShowInInspector]
        private readonly Type[]? _types = types;

        public void Invoke(object?[]? values)
        {
            MethodInfo? info;
            if (_types != null)
            {
                if (values == null || _types.Length > values.Length)
                {
                    Debug.LogError("Values not match to method arguments!");
                    return;
                }
                for (var i = 0; i < _types.Length; i++)
                    if (values[i] != null && values[i]?.GetType() != _types[i])
                    {
                        Debug.LogError("Values not match to method arguments!");
                        return;
                    }
                info = _host.GetType().GetMethod(_methodName, _types);
            }
            else
            {
                if (values is not null) values = null;
                info = _host.GetType().GetMethod(_methodName);
            }
            if (info != null) info.Invoke(_host, values);
            else Debug.LogError($"Method {_methodName} of {_host} not found!");
        }
        public bool Equals(GameObject host, string methodName, Type[]? types)
        {
            if (_host.GUID != host.GUID) return false;
            if (_methodName != methodName) return false;
            if (_types == null && types == null) return true;
            if (_types == null || types == null) return false;
            return _types.SequenceEqual(types);
        }
        protected bool Equals(EventAction other)
        {
            if (_host.GUID != other._host.GUID) return false;
            if (_methodName != other._methodName) return false;
            if (_types == null && other._types == null) return true;
            if (_types == null || other._types == null) return false;
            return _types.SequenceEqual(other._types);
        }

        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            return obj.GetType() == GetType() && Equals((EventAction)obj);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_host.GUID, _methodName, _types);
        }
    }
}



public class GameEvent : AbstractGameEvent
{
    public void Invoke() => base.Invoke();
    
    public GameEvent Add(Action action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    
    public GameEvent Remove(Action action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }

    public static GameEvent operator +(GameEvent gameEvent, Action action) => gameEvent.Add(action);
    
    public static GameEvent operator -(GameEvent gameEvent, Action action) => gameEvent.Remove(action);
}
public class GameEvent<T0> : AbstractGameEvent
{
    public void Invoke(T0 v0) => base.Invoke(v0);
    
    public GameEvent<T0> Add(Action action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0> Add(Action<T0> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    
    public GameEvent<T0> Remove(Action action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0> Remove(Action<T0> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }

    public static GameEvent<T0> operator +(GameEvent<T0> gameEvent, Action action) => gameEvent.Add(action);
    public static GameEvent<T0> operator +(GameEvent<T0> gameEvent, Action<T0> action) => gameEvent.Add(action);
    
    public static GameEvent<T0> operator -(GameEvent<T0> gameEvent, Action action) => gameEvent.Remove(action);
    public static GameEvent<T0> operator -(GameEvent<T0> gameEvent, Action<T0> action) => gameEvent.Remove(action);
}
public class GameEvent<T0, T1> : AbstractGameEvent
{
    public void Invoke(T0 v0, T1 v1) => base.Invoke(v0, v1);
    
    public GameEvent<T0, T1> Add(Action action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1> Add(Action<T0> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1> Add(Action<T0, T1> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    
    public GameEvent<T0, T1> Remove(Action action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1> Remove(Action<T0> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1> Remove(Action<T0, T1> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }

    public static GameEvent<T0, T1> operator +(GameEvent<T0, T1> gameEvent, Action action) => gameEvent.Add(action);
    public static GameEvent<T0, T1> operator +(GameEvent<T0, T1> gameEvent, Action<T0> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1> operator +(GameEvent<T0, T1> gameEvent, Action<T0, T1> action) => gameEvent.Add(action);
    
    public static GameEvent<T0, T1> operator -(GameEvent<T0, T1> gameEvent, Action action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1> operator -(GameEvent<T0, T1> gameEvent, Action<T0> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1> operator -(GameEvent<T0, T1> gameEvent, Action<T0, T1> action) => gameEvent.Remove(action);
}
public class GameEvent<T0, T1, T2> : AbstractGameEvent
{
    public void Invoke(T0 v0, T1 v1, T2 v2) => base.Invoke(v0, v1, v2);
    
    public GameEvent<T0, T1, T2> Add(Action action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2> Add(Action<T0> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2> Add(Action<T0, T1> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2> Add(Action<T0, T1, T2> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    
    public GameEvent<T0, T1, T2> Remove(Action action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2> Remove(Action<T0> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2> Remove(Action<T0, T1> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2> Remove(Action<T0, T1, T2> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }

    public static GameEvent<T0, T1, T2> operator +(GameEvent<T0, T1, T2> gameEvent, Action action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2> operator +(GameEvent<T0, T1, T2> gameEvent, Action<T0> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2> operator +(GameEvent<T0, T1, T2> gameEvent, Action<T0, T1> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2> operator +(GameEvent<T0, T1, T2> gameEvent, Action<T0, T1, T2> action) => gameEvent.Add(action);
    
    public static GameEvent<T0, T1, T2> operator -(GameEvent<T0, T1, T2> gameEvent, Action action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2> operator -(GameEvent<T0, T1, T2> gameEvent, Action<T0> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2> operator -(GameEvent<T0, T1, T2> gameEvent, Action<T0, T1> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2> operator -(GameEvent<T0, T1, T2> gameEvent, Action<T0, T1, T2> action) => gameEvent.Remove(action);
}
public class GameEvent<T0, T1, T2, T3> : AbstractGameEvent
{
    public void Invoke(T0 v0, T1 v1, T2 v2, T3 v3) => base.Invoke(v0, v1, v2, v3);
    
    public GameEvent<T0, T1, T2, T3> Add(Action action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3> Add(Action<T0> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3> Add(Action<T0, T1> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3> Add(Action<T0, T1, T2> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3> Add(Action<T0, T1, T2, T3> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    
    public GameEvent<T0, T1, T2, T3> Remove(Action action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3> Remove(Action<T0> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3> Remove(Action<T0, T1> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3> Remove(Action<T0, T1, T2> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3> Remove(Action<T0, T1, T2, T3> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }

    public static GameEvent<T0, T1, T2, T3> operator +(GameEvent<T0, T1, T2, T3> gameEvent, Action action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3> operator +(GameEvent<T0, T1, T2, T3> gameEvent, Action<T0> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3> operator +(GameEvent<T0, T1, T2, T3> gameEvent, Action<T0, T1> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3> operator +(GameEvent<T0, T1, T2, T3> gameEvent, Action<T0, T1, T2> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3> operator +(GameEvent<T0, T1, T2, T3> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Add(action);
    
    public static GameEvent<T0, T1, T2, T3> operator -(GameEvent<T0, T1, T2, T3> gameEvent, Action action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3> operator -(GameEvent<T0, T1, T2, T3> gameEvent, Action<T0> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3> operator -(GameEvent<T0, T1, T2, T3> gameEvent, Action<T0, T1> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3> operator -(GameEvent<T0, T1, T2, T3> gameEvent, Action<T0, T1, T2> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3> operator -(GameEvent<T0, T1, T2, T3> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Remove(action);
}
public class GameEvent<T0, T1, T2, T3, T4> : AbstractGameEvent
{
    public void Invoke(T0 v0, T1 v1, T2 v2, T3 v3, T4 v4) => base.Invoke(v0, v1, v2, v3, v4);
    
    public GameEvent<T0, T1, T2, T3, T4> Add(Action action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4> Add(Action<T0> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4> Add(Action<T0, T1> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4> Add(Action<T0, T1, T2> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4> Add(Action<T0, T1, T2, T3> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4> Add(Action<T0, T1, T2, T3, T4> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    
    public GameEvent<T0, T1, T2, T3, T4> Remove(Action action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4> Remove(Action<T0> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4> Remove(Action<T0, T1> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4> Remove(Action<T0, T1, T2> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4> Remove(Action<T0, T1, T2, T3> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4> Remove(Action<T0, T1, T2, T3, T4> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }

    public static GameEvent<T0, T1, T2, T3, T4> operator +(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4> operator +(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action<T0> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4> operator +(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action<T0, T1> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4> operator +(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action<T0, T1, T2> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4> operator +(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4> operator +(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action<T0, T1, T2, T3, T4> action) => gameEvent.Add(action);
    
    public static GameEvent<T0, T1, T2, T3, T4> operator -(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4> operator -(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action<T0> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4> operator -(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action<T0, T1> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4> operator -(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action<T0, T1, T2> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4> operator -(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4> operator -(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action<T0, T1, T2, T3, T4> action) => gameEvent.Remove(action);
}
public class GameEvent<T0, T1, T2, T3, T4, T5> : AbstractGameEvent
{
    public void Invoke(T0 v0, T1 v1, T2 v2, T3 v3, T4 v4, T5 v5) => base.Invoke(v0, v1, v2, v3, v4, v5);
    
    public GameEvent<T0, T1, T2, T3, T4, T5> Add(Action action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5> Add(Action<T0> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5> Add(Action<T0, T1> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5> Add(Action<T0, T1, T2> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5> Add(Action<T0, T1, T2, T3> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5> Add(Action<T0, T1, T2, T3, T4> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5> Add(Action<T0, T1, T2, T3, T4, T5> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    
    public GameEvent<T0, T1, T2, T3, T4, T5> Remove(Action action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5> Remove(Action<T0> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5> Remove(Action<T0, T1> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5> Remove(Action<T0, T1, T2> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5> Remove(Action<T0, T1, T2, T3> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5> Remove(Action<T0, T1, T2, T3, T4> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5> Remove(Action<T0, T1, T2, T3, T4, T5> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }

    public static GameEvent<T0, T1, T2, T3, T4, T5> operator +(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator +(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator +(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0, T1> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator +(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0, T1, T2> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator +(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator +(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0, T1, T2, T3, T4> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator +(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0, T1, T2, T3, T4, T5> action) => gameEvent.Add(action);
    
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator -(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator -(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator -(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0, T1> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator -(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0, T1, T2> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator -(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator -(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0, T1, T2, T3, T4> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator -(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0, T1, T2, T3, T4, T5> action) => gameEvent.Remove(action);
}
public class GameEvent<T0, T1, T2, T3, T4, T5, T6> : AbstractGameEvent
{
    public void Invoke(T0 v0, T1 v1, T2 v2, T3 v3, T4 v4, T5 v5, T6 v6) => base.Invoke(v0, v1, v2, v3, v4, v5, v6);
    
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Add(Action action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Add(Action<T0> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Add(Action<T0, T1> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Add(Action<T0, T1, T2> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Add(Action<T0, T1, T2, T3> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Add(Action<T0, T1, T2, T3, T4> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Add(Action<T0, T1, T2, T3, T4, T5> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Add(Action<T0, T1, T2, T3, T4, T5, T6> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Remove(Action action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Remove(Action<T0> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Remove(Action<T0, T1> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Remove(Action<T0, T1, T2> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Remove(Action<T0, T1, T2, T3> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Remove(Action<T0, T1, T2, T3, T4> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Remove(Action<T0, T1, T2, T3, T4, T5> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Remove(Action<T0, T1, T2, T3, T4, T5, T6> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }

    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1, T2> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1, T2, T3, T4> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1, T2, T3, T4, T5> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6> action) => gameEvent.Add(action);
    
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1, T2> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1, T2, T3, T4> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1, T2, T3, T4, T5> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6> action) => gameEvent.Remove(action);
}
public class GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> : AbstractGameEvent
{
    public void Invoke(T0 v0, T1 v1, T2 v2, T3 v3, T4 v4, T5 v5, T6 v6, T7 v7) => base.Invoke(v0, v1, v2, v3, v4, v5, v6, v7);
    
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Add(Action action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Add(Action<T0> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Add(Action<T0, T1> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Add(Action<T0, T1, T2> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Add(Action<T0, T1, T2, T3> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Add(Action<T0, T1, T2, T3, T4> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Add(Action<T0, T1, T2, T3, T4, T5> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Add(Action<T0, T1, T2, T3, T4, T5, T6> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Add(Action<T0, T1, T2, T3, T4, T5, T6, T7> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Add(obj, action.Method);
        return this;
    }
    
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Remove(Action action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Remove(Action<T0> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Remove(Action<T0, T1> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Remove(Action<T0, T1, T2> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Remove(Action<T0, T1, T2, T3> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Remove(Action<T0, T1, T2, T3, T4> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Remove(Action<T0, T1, T2, T3, T4, T5> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Remove(Action<T0, T1, T2, T3, T4, T5, T6> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Remove(Action<T0, T1, T2, T3, T4, T5, T6, T7> action)
    {
        if (action.Target is not GameObject obj)
        {
            Debug.LogError("Action target is not a game object!");
            return this;
        }
        Remove(obj, action.Method);
        return this;
    }

    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2, T3, T4> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2, T3, T4, T5> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6> action) => gameEvent.Add(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6, T7> action) => gameEvent.Add(action);
    
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2, T3, T4> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2, T3, T4, T5> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6> action) => gameEvent.Remove(action);
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6, T7> action) => gameEvent.Remove(action);
}