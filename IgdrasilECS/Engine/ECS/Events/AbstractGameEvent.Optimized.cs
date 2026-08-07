using System.Linq.Expressions;
using System.Reflection;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilLogging.Engine.Logging;

namespace IgdrasilEngine.Engine.ECS.Events;

/// <summary>
/// Оптимизированное событие игры с кешированием делегатов и компиляцией выражений
/// </summary>
public class AbstractGameEventOptimized : GameObject
{
    /// <summary>
    /// Логгер для вывода ошибок и информации
    /// </summary>
    public static ILogger? Logger { get; set; }

    /// <summary>
    /// Скомпилированные делегаты действий для быстрого вызова
    /// </summary>
    [SerializableField("Events"), ShowInInspector]
    protected readonly List<EventActionOptimized> Events = [];

    /// <summary>
    /// Вызвать все привязанные действия с переданными параметрами
    /// </summary>
    /// <param name="values">Параметры для передачи действиям</param>
    protected void Invoke(params object?[]? values)
    {
        // Быстрый путь для часто вызываемых событий
        int count = Events.Count;
        if (count == 0) return;
        
        if (count == 1)
        {
            Events[0].Invoke(values);
        }
        else
        {
            // Используем цикл вместо LINQ для лучшей производительности
            for (int i = 0; i < count; i++)
                Events[i].Invoke(values);
        }
    }

    /// <summary>
    /// Добавить действие к событию
    /// </summary>
    /// <param name="host">Объект-хост действия</param>
    /// <param name="info">Информация о методе действия</param>
    protected void Add(GameObject host, MethodInfo info)
    {
        // Проверка валидности перед компиляцией
        if (host == null || info == null)
        {
            Logger?.Error("Host or MethodInfo cannot be null!");
            return;
        }

        try
        {
            var action = EventActionOptimized.Create(host, info);
            Events.Add(action);
        }
        catch (Exception ex)
        {
            Logger?.Error($"Failed to add event action: {ex.Message}");
        }
    }

    /// <summary>
    /// Добавить действие к событию
    /// </summary>
    /// <param name="host">Объект-хост действия</param>
    /// <param name="info">Информация о методе действия</param>
    protected void Add(object? host, MethodInfo info)
    {
        if (host is not GameObject obj)
        {
            Logger?.Error("Action target is not a game object!");
            return;
        }
        Add(obj, info);
    }

    /// <summary>
    /// Удалить действие из события
    /// </summary>
    /// <param name="host">Объект-хост действия</param>
    /// <param name="info">Информация о методе действия</param>
    protected void Remove(GameObject host, MethodInfo info)
    {
        if (host == null || info == null)
        {
            Logger?.Error("Host or MethodInfo cannot be null!");
            return;
        }

        // Удалить все совпадающие действия
        Events.RemoveAll(action => action.Matches(host, info));
    }

    /// <summary>
    /// Удалить действие из события
    /// </summary>
    /// <param name="host">Объект-хост действия</param>
    /// <param name="info">Информация о методе действия</param>
    protected void Remove(object? host, MethodInfo info)
    {
        if (host is not GameObject obj)
        {
            Logger?.Error("Action target is not a game object!");
            return;
        }
        Remove(obj, info);
    }

    /// <summary>
    /// Оптимизированное действие события с скомпилированным делегатом
    /// </summary>
    protected class EventActionOptimized
    {
        /// <summary>
        /// Объект-хост действия
        /// </summary>
        [SerializableField, ShowInInspector]
        private readonly GameObject _host;

        /// <summary>
        /// Имя метода для сравнения при удалении
        /// </summary>
        [SerializableField, ShowInInspector]
        private readonly string _methodName;

        /// <summary>
        /// Типы аргументов метода
        /// </summary>
        [SerializableField, ShowInInspector]
        private readonly Type[]? _types;

        /// <summary>
        /// Скомпилированный делегат для быстрого вызова
        /// Сигнатура: object (host), object?[]? (parameters) -> void
        /// </summary>
        private readonly Action<object?[]?>? _compiledDelegate;

        /// <summary>
        /// Кешированная информация о методе для проверки типов
        /// </summary>
        private readonly MethodInfo? _methodInfo;

        private EventActionOptimized() { }

        private EventActionOptimized(GameObject host, MethodInfo info, Action<object?[]?>? compiledDelegate)
        {
            _host = host;
            _methodName = info.Name;
            _types = info.GetParameters().Select(p => p.ParameterType).ToArray();
            _methodInfo = info;
            _compiledDelegate = compiledDelegate;
        }

        /// <summary>
        /// Создать оптимизированное действие с компилированием делегата
        /// </summary>
        public static EventActionOptimized Create(GameObject host, MethodInfo methodInfo)
        {
            Action<object?[]?>? compiledDelegate = null;

            try
            {
                // Попытка скомпилировать делегат один раз через Expression Trees
                compiledDelegate = CompileDelegate(host, methodInfo);
            }
            catch (Exception ex)
            {
                Logger?.Error($"Failed to compile delegate for {methodInfo.Name}: {ex.Message}. Using fallback reflection.");
                // Fallback на рефлексию если компиляция не удалась
            }

            return new EventActionOptimized(host, methodInfo, compiledDelegate);
        }

        /// <summary>
        /// Скомпилировать делегат используя Expression Trees для быстрого вызова
        /// </summary>
        private static Action<object?[]?>? CompileDelegate(GameObject host, MethodInfo methodInfo)
        {
            try
            {
                // Создать параметры выражения
                var parameterExpr = Expression.Parameter(typeof(object?[]), "parameters");
                var hostExpr = Expression.Constant(host);

                // Создать вызов метода
                var parameterInfos = methodInfo.GetParameters();
                Expression[]? args = null;

                if (parameterInfos.Length > 0)
                {
                    args = new Expression[parameterInfos.Length];
                    for (int i = 0; i < parameterInfos.Length; i++)
                    {
                        var paramType = parameterInfos[i].ParameterType;
                        // parameters[i] -> cast to paramType
                        args[i] = Expression.Convert(
                            Expression.ArrayIndex(parameterExpr, Expression.Constant(i)),
                            paramType
                        );
                    }
                }

                // Создать вызов метода
                Expression callExpr = Expression.Call(hostExpr, methodInfo, args ?? []);

                // Создать лямбду
                var lambda = Expression.Lambda<Action<object?[]?>>(callExpr, parameterExpr);

                // Скомпилировать
                return lambda.Compile();
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Вызвать действие с переданными параметрами
        /// </summary>
        public void Invoke(object?[]? values)
        {
            // Если есть скомпилированный делегат - использовать его (быстрый путь)
            if (_compiledDelegate != null)
            {
                try
                {
                    _compiledDelegate.Invoke(values);
                }
                catch (Exception ex)
                {
                    Logger?.Error($"Error invoking compiled delegate {_methodName}: {ex.Message}");
                }
                return;
            }

            // Fallback на рефлексию если компиляция не удалась
            InvokeFallback(values);
        }

        /// <summary>
        /// Вызвать через рефлексию как fallback
        /// </summary>
        private void InvokeFallback(object?[]? values)
        {
            try
            {
                MethodInfo? info;
                if (_types != null && _types.Length > 0)
                {
                    // Проверить, что параметры совпадают
                    if (values == null || _types.Length > values.Length)
                    {
                        Logger?.Error("Values not match to method arguments!");
                        return;
                    }

                    // Проверить типы параметров
                    for (int i = 0; i < _types.Length; i++)
                    {
                        if (values[i] != null && values[i]?.GetType() != _types[i])
                        {
                            Logger?.Error($"Parameter {i} type mismatch: expected {_types[i].Name}, got {values[i]?.GetType().Name}");
                            return;
                        }
                    }

                    info = _host.GetType().GetMethod(_methodName, _types);
                }
                else
                {
                    // Методы без параметров
                    info = _host.GetType().GetMethod(_methodName, Type.EmptyTypes);
                }

                if (info != null)
                {
                    info.Invoke(_host, values);
                }
                else
                {
                    Logger?.Error($"Method {_methodName} with signature not found on {_host.GetType().Name}!");
                }
            }
            catch (Exception ex)
            {
                Logger?.Error($"Error invoking fallback {_methodName}: {ex.Message}");
            }
        }

        /// <summary>
        /// Проверить совпадение с методом
        /// </summary>
        public bool Matches(GameObject host, MethodInfo methodInfo)
        {
            if (_host.GUID != host.GUID) return false;
            if (_methodName != methodInfo.Name) return false;

            var paramTypes = methodInfo.GetParameters().Select(p => p.ParameterType).ToArray();
            if (_types == null && paramTypes.Length == 0) return true;
            if (_types == null || paramTypes.Length == 0) return false;

            return _types.SequenceEqual(paramTypes);
        }

        /// <summary>
        /// Получить хост действия
        /// </summary>
        public GameObject GetHost() => _host;

        /// <summary>
        /// Получить имя метода действия
        /// </summary>
        public string GetMethodName() => _methodName;
    }
}
