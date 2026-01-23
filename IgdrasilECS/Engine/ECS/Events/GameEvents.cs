namespace IgdrasilEngine.Engine.ECS.Events;

/// <summary>
/// Событие игры с 0 параметрами
/// </summary>
public class GameEvent : AbstractGameEventOptimized
{
    /// <summary>
    /// Вызвать все привязанные действия с переданными параметрами
    /// </summary>
    public void Invoke() => base.Invoke();
    
    /// <summary>
    /// Добавить действие c 0 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent Add(Action action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 0 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent Remove(Action action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 0 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent operator +(GameEvent gameEvent, Action action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 0 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent operator -(GameEvent gameEvent, Action action) => gameEvent.Remove(action);
}

/// <summary>
/// Событие игры с 1 параметрами
/// </summary>
/// <typeparam name="T0">Тип 1 параметра</typeparam>
public class GameEvent<T0> : AbstractGameEventOptimized
{
    /// <summary>
    /// Вызвать все привязанные действия с переданными параметрами
    /// </summary>
    /// <param name="v0">Параметр 1</param>
    public void Invoke(T0 v0) => base.Invoke(v0);
    
    /// <summary>
    /// Добавить действие c 0 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0> Add(Action action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 0 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0> Remove(Action action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 0 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0> operator +(GameEvent<T0> gameEvent, Action action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 0 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0> operator -(GameEvent<T0> gameEvent, Action action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 1 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0> Add(Action<T0> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 1 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0> Remove(Action<T0> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 1 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0> operator +(GameEvent<T0> gameEvent, Action<T0> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 1 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0> operator -(GameEvent<T0> gameEvent, Action<T0> action) => gameEvent.Remove(action);
}

/// <summary>
/// Событие игры с 2 параметрами
/// </summary>
/// <typeparam name="T0">Тип 1 параметра</typeparam>
/// <typeparam name="T1">Тип 2 параметра</typeparam>
public class GameEvent<T0, T1> : AbstractGameEventOptimized
{
    /// <summary>
    /// Вызвать все привязанные действия с переданными параметрами
    /// </summary>
    /// <param name="v0">Параметр 1</param>
    /// <param name="v1">Параметр 2</param>
    public void Invoke(T0 v0, T1 v1) => base.Invoke(v0, v1);
    
    /// <summary>
    /// Добавить действие c 0 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1> Add(Action action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 0 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1> Remove(Action action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 0 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1> operator +(GameEvent<T0, T1> gameEvent, Action action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 0 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1> operator -(GameEvent<T0, T1> gameEvent, Action action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 1 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1> Add(Action<T0> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 1 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1> Remove(Action<T0> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 1 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1> operator +(GameEvent<T0, T1> gameEvent, Action<T0> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 1 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1> operator -(GameEvent<T0, T1> gameEvent, Action<T0> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 2 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1> Add(Action<T0, T1> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 2 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1> Remove(Action<T0, T1> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 2 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1> operator +(GameEvent<T0, T1> gameEvent, Action<T0, T1> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 2 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1> operator -(GameEvent<T0, T1> gameEvent, Action<T0, T1> action) => gameEvent.Remove(action);
}

/// <summary>
/// Событие игры с 3 параметрами
/// </summary>
/// <typeparam name="T0">Тип 1 параметра</typeparam>
/// <typeparam name="T1">Тип 2 параметра</typeparam>
/// <typeparam name="T2">Тип 3 параметра</typeparam>
public class GameEvent<T0, T1, T2> : AbstractGameEventOptimized
{
    /// <summary>
    /// Вызвать все привязанные действия с переданными параметрами
    /// </summary>
    /// <param name="v0">Параметр 1</param>
    /// <param name="v1">Параметр 2</param>
    /// <param name="v2">Параметр 3</param>
    public void Invoke(T0 v0, T1 v1, T2 v2) => base.Invoke(v0, v1, v2);
    
    /// <summary>
    /// Добавить действие c 0 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2> Add(Action action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 0 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2> Remove(Action action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 0 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2> operator +(GameEvent<T0, T1, T2> gameEvent, Action action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 0 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2> operator -(GameEvent<T0, T1, T2> gameEvent, Action action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 1 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2> Add(Action<T0> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 1 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2> Remove(Action<T0> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 1 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2> operator +(GameEvent<T0, T1, T2> gameEvent, Action<T0> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 1 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2> operator -(GameEvent<T0, T1, T2> gameEvent, Action<T0> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 2 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2> Add(Action<T0, T1> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 2 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2> Remove(Action<T0, T1> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 2 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2> operator +(GameEvent<T0, T1, T2> gameEvent, Action<T0, T1> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 2 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2> operator -(GameEvent<T0, T1, T2> gameEvent, Action<T0, T1> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 3 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2> Add(Action<T0, T1, T2> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 3 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2> Remove(Action<T0, T1, T2> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 3 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2> operator +(GameEvent<T0, T1, T2> gameEvent, Action<T0, T1, T2> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 3 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2> operator -(GameEvent<T0, T1, T2> gameEvent, Action<T0, T1, T2> action) => gameEvent.Remove(action);
}

/// <summary>
/// Событие игры с 4 параметрами
/// </summary>
/// <typeparam name="T0">Тип 1 параметра</typeparam>
/// <typeparam name="T1">Тип 2 параметра</typeparam>
/// <typeparam name="T2">Тип 3 параметра</typeparam>
/// <typeparam name="T3">Тип 4 параметра</typeparam>
public class GameEvent<T0, T1, T2, T3> : AbstractGameEventOptimized
{
    /// <summary>
    /// Вызвать все привязанные действия с переданными параметрами
    /// </summary>
    /// <param name="v0">Параметр 1</param>
    /// <param name="v1">Параметр 2</param>
    /// <param name="v2">Параметр 3</param>
    /// <param name="v3">Параметр 4</param>
    public void Invoke(T0 v0, T1 v1, T2 v2, T3 v3) => base.Invoke(v0, v1, v2, v3);
    
    /// <summary>
    /// Добавить действие c 0 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3> Add(Action action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 0 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3> Remove(Action action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 0 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3> operator +(GameEvent<T0, T1, T2, T3> gameEvent, Action action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 0 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3> operator -(GameEvent<T0, T1, T2, T3> gameEvent, Action action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 1 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3> Add(Action<T0> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 1 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3> Remove(Action<T0> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 1 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3> operator +(GameEvent<T0, T1, T2, T3> gameEvent, Action<T0> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 1 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3> operator -(GameEvent<T0, T1, T2, T3> gameEvent, Action<T0> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 2 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3> Add(Action<T0, T1> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 2 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3> Remove(Action<T0, T1> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 2 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3> operator +(GameEvent<T0, T1, T2, T3> gameEvent, Action<T0, T1> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 2 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3> operator -(GameEvent<T0, T1, T2, T3> gameEvent, Action<T0, T1> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 3 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3> Add(Action<T0, T1, T2> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 3 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3> Remove(Action<T0, T1, T2> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 3 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3> operator +(GameEvent<T0, T1, T2, T3> gameEvent, Action<T0, T1, T2> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 3 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3> operator -(GameEvent<T0, T1, T2, T3> gameEvent, Action<T0, T1, T2> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 4 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3> Add(Action<T0, T1, T2, T3> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 4 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3> Remove(Action<T0, T1, T2, T3> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 4 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3> operator +(GameEvent<T0, T1, T2, T3> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 4 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3> operator -(GameEvent<T0, T1, T2, T3> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Remove(action);
}

/// <summary>
/// Событие игры с 5 параметрами
/// </summary>
/// <typeparam name="T0">Тип 1 параметра</typeparam>
/// <typeparam name="T1">Тип 2 параметра</typeparam>
/// <typeparam name="T2">Тип 3 параметра</typeparam>
/// <typeparam name="T3">Тип 4 параметра</typeparam>
/// <typeparam name="T4">Тип 5 параметра</typeparam>
public class GameEvent<T0, T1, T2, T3, T4> : AbstractGameEventOptimized
{
    /// <summary>
    /// Вызвать все привязанные действия с переданными параметрами
    /// </summary>
    /// <param name="v0">Параметр 1</param>
    /// <param name="v1">Параметр 2</param>
    /// <param name="v2">Параметр 3</param>
    /// <param name="v3">Параметр 4</param>
    /// <param name="v4">Параметр 5</param>
    public void Invoke(T0 v0, T1 v1, T2 v2, T3 v3, T4 v4) => base.Invoke(v0, v1, v2, v3, v4);
    
    /// <summary>
    /// Добавить действие c 0 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4> Add(Action action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 0 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4> Remove(Action action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 0 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4> operator +(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 0 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4> operator -(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 1 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4> Add(Action<T0> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 1 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4> Remove(Action<T0> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 1 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4> operator +(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action<T0> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 1 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4> operator -(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action<T0> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 2 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4> Add(Action<T0, T1> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 2 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4> Remove(Action<T0, T1> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 2 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4> operator +(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action<T0, T1> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 2 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4> operator -(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action<T0, T1> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 3 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4> Add(Action<T0, T1, T2> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 3 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4> Remove(Action<T0, T1, T2> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 3 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4> operator +(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action<T0, T1, T2> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 3 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4> operator -(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action<T0, T1, T2> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 4 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4> Add(Action<T0, T1, T2, T3> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 4 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4> Remove(Action<T0, T1, T2, T3> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 4 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4> operator +(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 4 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4> operator -(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 5 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4> Add(Action<T0, T1, T2, T3, T4> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 5 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4> Remove(Action<T0, T1, T2, T3, T4> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 5 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4> operator +(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action<T0, T1, T2, T3, T4> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 5 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4> operator -(GameEvent<T0, T1, T2, T3, T4> gameEvent, Action<T0, T1, T2, T3, T4> action) => gameEvent.Remove(action);
}

/// <summary>
/// Событие игры с 6 параметрами
/// </summary>
/// <typeparam name="T0">Тип 1 параметра</typeparam>
/// <typeparam name="T1">Тип 2 параметра</typeparam>
/// <typeparam name="T2">Тип 3 параметра</typeparam>
/// <typeparam name="T3">Тип 4 параметра</typeparam>
/// <typeparam name="T4">Тип 5 параметра</typeparam>
/// <typeparam name="T5">Тип 6 параметра</typeparam>
public class GameEvent<T0, T1, T2, T3, T4, T5> : AbstractGameEventOptimized
{
    /// <summary>
    /// Вызвать все привязанные действия с переданными параметрами
    /// </summary>
    /// <param name="v0">Параметр 1</param>
    /// <param name="v1">Параметр 2</param>
    /// <param name="v2">Параметр 3</param>
    /// <param name="v3">Параметр 4</param>
    /// <param name="v4">Параметр 5</param>
    /// <param name="v5">Параметр 6</param>
    public void Invoke(T0 v0, T1 v1, T2 v2, T3 v3, T4 v4, T5 v5) => base.Invoke(v0, v1, v2, v3, v4, v5);
    
    /// <summary>
    /// Добавить действие c 0 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5> Add(Action action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 0 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5> Remove(Action action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 0 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator +(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 0 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator -(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 1 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5> Add(Action<T0> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 1 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5> Remove(Action<T0> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 1 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator +(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 1 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator -(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 2 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5> Add(Action<T0, T1> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 2 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5> Remove(Action<T0, T1> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 2 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator +(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0, T1> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 2 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator -(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0, T1> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 3 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5> Add(Action<T0, T1, T2> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 3 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5> Remove(Action<T0, T1, T2> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 3 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator +(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0, T1, T2> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 3 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator -(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0, T1, T2> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 4 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5> Add(Action<T0, T1, T2, T3> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 4 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5> Remove(Action<T0, T1, T2, T3> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 4 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator +(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 4 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator -(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 5 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5> Add(Action<T0, T1, T2, T3, T4> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 5 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5> Remove(Action<T0, T1, T2, T3, T4> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 5 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator +(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0, T1, T2, T3, T4> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 5 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator -(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0, T1, T2, T3, T4> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 6 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5> Add(Action<T0, T1, T2, T3, T4, T5> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 6 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5> Remove(Action<T0, T1, T2, T3, T4, T5> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 6 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator +(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0, T1, T2, T3, T4, T5> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 6 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5> operator -(GameEvent<T0, T1, T2, T3, T4, T5> gameEvent, Action<T0, T1, T2, T3, T4, T5> action) => gameEvent.Remove(action);
}

/// <summary>
/// Событие игры с 7 параметрами
/// </summary>
/// <typeparam name="T0">Тип 1 параметра</typeparam>
/// <typeparam name="T1">Тип 2 параметра</typeparam>
/// <typeparam name="T2">Тип 3 параметра</typeparam>
/// <typeparam name="T3">Тип 4 параметра</typeparam>
/// <typeparam name="T4">Тип 5 параметра</typeparam>
/// <typeparam name="T5">Тип 6 параметра</typeparam>
/// <typeparam name="T6">Тип 7 параметра</typeparam>
public class GameEvent<T0, T1, T2, T3, T4, T5, T6> : AbstractGameEventOptimized
{
    /// <summary>
    /// Вызвать все привязанные действия с переданными параметрами
    /// </summary>
    /// <param name="v0">Параметр 1</param>
    /// <param name="v1">Параметр 2</param>
    /// <param name="v2">Параметр 3</param>
    /// <param name="v3">Параметр 4</param>
    /// <param name="v4">Параметр 5</param>
    /// <param name="v5">Параметр 6</param>
    /// <param name="v6">Параметр 7</param>
    public void Invoke(T0 v0, T1 v1, T2 v2, T3 v3, T4 v4, T5 v5, T6 v6) => base.Invoke(v0, v1, v2, v3, v4, v5, v6);
    
    /// <summary>
    /// Добавить действие c 0 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Add(Action action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 0 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Remove(Action action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 0 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 0 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 1 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Add(Action<T0> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 1 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Remove(Action<T0> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 1 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 1 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 2 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Add(Action<T0, T1> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 2 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Remove(Action<T0, T1> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 2 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 2 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 3 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Add(Action<T0, T1, T2> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 3 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Remove(Action<T0, T1, T2> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 3 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1, T2> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 3 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1, T2> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 4 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Add(Action<T0, T1, T2, T3> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 4 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Remove(Action<T0, T1, T2, T3> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 4 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 4 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 5 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Add(Action<T0, T1, T2, T3, T4> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 5 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Remove(Action<T0, T1, T2, T3, T4> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 5 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1, T2, T3, T4> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 5 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1, T2, T3, T4> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 6 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Add(Action<T0, T1, T2, T3, T4, T5> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 6 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Remove(Action<T0, T1, T2, T3, T4, T5> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 6 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1, T2, T3, T4, T5> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 6 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1, T2, T3, T4, T5> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 7 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Add(Action<T0, T1, T2, T3, T4, T5, T6> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 7 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6> Remove(Action<T0, T1, T2, T3, T4, T5, T6> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 7 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 7 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6> action) => gameEvent.Remove(action);
}

/// <summary>
/// Событие игры с 8 параметрами
/// </summary>
/// <typeparam name="T0">Тип 1 параметра</typeparam>
/// <typeparam name="T1">Тип 2 параметра</typeparam>
/// <typeparam name="T2">Тип 3 параметра</typeparam>
/// <typeparam name="T3">Тип 4 параметра</typeparam>
/// <typeparam name="T4">Тип 5 параметра</typeparam>
/// <typeparam name="T5">Тип 6 параметра</typeparam>
/// <typeparam name="T6">Тип 7 параметра</typeparam>
/// <typeparam name="T7">Тип 8 параметра</typeparam>
public class GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> : AbstractGameEventOptimized
{
    /// <summary>
    /// Вызвать все привязанные действия с переданными параметрами
    /// </summary>
    /// <param name="v0">Параметр 1</param>
    /// <param name="v1">Параметр 2</param>
    /// <param name="v2">Параметр 3</param>
    /// <param name="v3">Параметр 4</param>
    /// <param name="v4">Параметр 5</param>
    /// <param name="v5">Параметр 6</param>
    /// <param name="v6">Параметр 7</param>
    /// <param name="v7">Параметр 8</param>
    public void Invoke(T0 v0, T1 v1, T2 v2, T3 v3, T4 v4, T5 v5, T6 v6, T7 v7) => base.Invoke(v0, v1, v2, v3, v4, v5, v6, v7);
    
    /// <summary>
    /// Добавить действие c 0 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Add(Action action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 0 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Remove(Action action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 0 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 0 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 1 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Add(Action<T0> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 1 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Remove(Action<T0> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 1 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 1 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 2 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Add(Action<T0, T1> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 2 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Remove(Action<T0, T1> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 2 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 2 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 3 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Add(Action<T0, T1, T2> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 3 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Remove(Action<T0, T1, T2> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 3 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 3 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 4 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Add(Action<T0, T1, T2, T3> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 4 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Remove(Action<T0, T1, T2, T3> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 4 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 4 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 5 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Add(Action<T0, T1, T2, T3, T4> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 5 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Remove(Action<T0, T1, T2, T3, T4> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 5 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2, T3, T4> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 5 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2, T3, T4> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 6 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Add(Action<T0, T1, T2, T3, T4, T5> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 6 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Remove(Action<T0, T1, T2, T3, T4, T5> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 6 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2, T3, T4, T5> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 6 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2, T3, T4, T5> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 7 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Add(Action<T0, T1, T2, T3, T4, T5, T6> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 7 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Remove(Action<T0, T1, T2, T3, T4, T5, T6> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 7 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 7 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 8 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Add(Action<T0, T1, T2, T3, T4, T5, T6, T7> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 8 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> Remove(Action<T0, T1, T2, T3, T4, T5, T6, T7> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 8 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6, T7> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 8 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6, T7> action) => gameEvent.Remove(action);
}

/// <summary>
/// Событие игры с 9 параметрами
/// </summary>
/// <typeparam name="T0">Тип 1 параметра</typeparam>
/// <typeparam name="T1">Тип 2 параметра</typeparam>
/// <typeparam name="T2">Тип 3 параметра</typeparam>
/// <typeparam name="T3">Тип 4 параметра</typeparam>
/// <typeparam name="T4">Тип 5 параметра</typeparam>
/// <typeparam name="T5">Тип 6 параметра</typeparam>
/// <typeparam name="T6">Тип 7 параметра</typeparam>
/// <typeparam name="T7">Тип 8 параметра</typeparam>
/// <typeparam name="T8">Тип 9 параметра</typeparam>
public class GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> : AbstractGameEventOptimized
{
    /// <summary>
    /// Вызвать все привязанные действия с переданными параметрами
    /// </summary>
    /// <param name="v0">Параметр 1</param>
    /// <param name="v1">Параметр 2</param>
    /// <param name="v2">Параметр 3</param>
    /// <param name="v3">Параметр 4</param>
    /// <param name="v4">Параметр 5</param>
    /// <param name="v5">Параметр 6</param>
    /// <param name="v6">Параметр 7</param>
    /// <param name="v7">Параметр 8</param>
    /// <param name="v8">Параметр 9</param>
    public void Invoke(T0 v0, T1 v1, T2 v2, T3 v3, T4 v4, T5 v5, T6 v6, T7 v7, T8 v8) => base.Invoke(v0, v1, v2, v3, v4, v5, v6, v7, v8);
    
    /// <summary>
    /// Добавить действие c 0 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> Add(Action action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 0 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> Remove(Action action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 0 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> gameEvent, Action action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 0 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> gameEvent, Action action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 1 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> Add(Action<T0> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 1 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> Remove(Action<T0> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 1 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> gameEvent, Action<T0> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 1 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> gameEvent, Action<T0> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 2 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> Add(Action<T0, T1> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 2 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> Remove(Action<T0, T1> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 2 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> gameEvent, Action<T0, T1> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 2 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> gameEvent, Action<T0, T1> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 3 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> Add(Action<T0, T1, T2> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 3 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> Remove(Action<T0, T1, T2> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 3 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> gameEvent, Action<T0, T1, T2> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 3 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> gameEvent, Action<T0, T1, T2> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 4 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> Add(Action<T0, T1, T2, T3> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 4 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> Remove(Action<T0, T1, T2, T3> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 4 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 4 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 5 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> Add(Action<T0, T1, T2, T3, T4> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 5 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> Remove(Action<T0, T1, T2, T3, T4> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 5 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> gameEvent, Action<T0, T1, T2, T3, T4> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 5 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> gameEvent, Action<T0, T1, T2, T3, T4> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 6 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> Add(Action<T0, T1, T2, T3, T4, T5> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 6 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> Remove(Action<T0, T1, T2, T3, T4, T5> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 6 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> gameEvent, Action<T0, T1, T2, T3, T4, T5> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 6 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> gameEvent, Action<T0, T1, T2, T3, T4, T5> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 7 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> Add(Action<T0, T1, T2, T3, T4, T5, T6> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 7 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> Remove(Action<T0, T1, T2, T3, T4, T5, T6> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 7 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 7 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 8 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> Add(Action<T0, T1, T2, T3, T4, T5, T6, T7> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 8 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> Remove(Action<T0, T1, T2, T3, T4, T5, T6, T7> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 8 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6, T7> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 8 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6, T7> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 9 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> Add(Action<T0, T1, T2, T3, T4, T5, T6, T7, T8> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 9 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> Remove(Action<T0, T1, T2, T3, T4, T5, T6, T7, T8> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 9 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6, T7, T8> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 9 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6, T7, T8> action) => gameEvent.Remove(action);
}

/// <summary>
/// Событие игры с 10 параметрами
/// </summary>
/// <typeparam name="T0">Тип 1 параметра</typeparam>
/// <typeparam name="T1">Тип 2 параметра</typeparam>
/// <typeparam name="T2">Тип 3 параметра</typeparam>
/// <typeparam name="T3">Тип 4 параметра</typeparam>
/// <typeparam name="T4">Тип 5 параметра</typeparam>
/// <typeparam name="T5">Тип 6 параметра</typeparam>
/// <typeparam name="T6">Тип 7 параметра</typeparam>
/// <typeparam name="T7">Тип 8 параметра</typeparam>
/// <typeparam name="T8">Тип 9 параметра</typeparam>
/// <typeparam name="T9">Тип 10 параметра</typeparam>
public class GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> : AbstractGameEventOptimized
{
    /// <summary>
    /// Вызвать все привязанные действия с переданными параметрами
    /// </summary>
    /// <param name="v0">Параметр 1</param>
    /// <param name="v1">Параметр 2</param>
    /// <param name="v2">Параметр 3</param>
    /// <param name="v3">Параметр 4</param>
    /// <param name="v4">Параметр 5</param>
    /// <param name="v5">Параметр 6</param>
    /// <param name="v6">Параметр 7</param>
    /// <param name="v7">Параметр 8</param>
    /// <param name="v8">Параметр 9</param>
    /// <param name="v9">Параметр 10</param>
    public void Invoke(T0 v0, T1 v1, T2 v2, T3 v3, T4 v4, T5 v5, T6 v6, T7 v7, T8 v8, T9 v9) => base.Invoke(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9);
    
    /// <summary>
    /// Добавить действие c 0 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Add(Action action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 0 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Remove(Action action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 0 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 0 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 1 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Add(Action<T0> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 1 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Remove(Action<T0> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 1 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action<T0> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 1 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action<T0> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 2 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Add(Action<T0, T1> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 2 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Remove(Action<T0, T1> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 2 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action<T0, T1> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 2 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action<T0, T1> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 3 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Add(Action<T0, T1, T2> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 3 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Remove(Action<T0, T1, T2> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 3 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action<T0, T1, T2> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 3 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action<T0, T1, T2> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 4 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Add(Action<T0, T1, T2, T3> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 4 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Remove(Action<T0, T1, T2, T3> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 4 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 4 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action<T0, T1, T2, T3> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 5 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Add(Action<T0, T1, T2, T3, T4> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 5 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Remove(Action<T0, T1, T2, T3, T4> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 5 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action<T0, T1, T2, T3, T4> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 5 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action<T0, T1, T2, T3, T4> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 6 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Add(Action<T0, T1, T2, T3, T4, T5> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 6 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Remove(Action<T0, T1, T2, T3, T4, T5> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 6 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action<T0, T1, T2, T3, T4, T5> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 6 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action<T0, T1, T2, T3, T4, T5> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 7 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Add(Action<T0, T1, T2, T3, T4, T5, T6> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 7 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Remove(Action<T0, T1, T2, T3, T4, T5, T6> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 7 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 7 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 8 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Add(Action<T0, T1, T2, T3, T4, T5, T6, T7> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 8 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Remove(Action<T0, T1, T2, T3, T4, T5, T6, T7> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 8 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6, T7> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 8 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6, T7> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 9 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Add(Action<T0, T1, T2, T3, T4, T5, T6, T7, T8> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 9 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Remove(Action<T0, T1, T2, T3, T4, T5, T6, T7, T8> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 9 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6, T7, T8> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 9 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6, T7, T8> action) => gameEvent.Remove(action);
    
    /// <summary>
    /// Добавить действие c 10 параметрами к событию
    /// </summary>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Add(Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> action)
    {
       Add(action.Target, action.Method);
        return this;
    }

    /// <summary>
    /// Удалить действие c 10 параметрами из события
    /// </summary>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Remove(Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> action)
    {
       Remove(action.Target, action.Method);
        return this;
    }
    
    /// <summary>
    /// Оператор добавления действия с 10 параметрами к событию
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для добавления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator +(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> action) => gameEvent.Add(action);
    
    /// <summary>
    /// Оператор удаления действия с 10 параметрами из события
    /// </summary>
    /// <param name="gameEvent">Событие игры</param>
    /// <param name="action">Действие для удаления</param>
    /// <returns>Текущий объект события</returns>
    public static GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> operator -(GameEvent<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> gameEvent, Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> action) => gameEvent.Remove(action);
}