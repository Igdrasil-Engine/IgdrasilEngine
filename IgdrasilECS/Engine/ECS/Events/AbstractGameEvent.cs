using System.Reflection;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilLogging.Engine.Logging;

namespace IgdrasilEngine.Engine.ECS.Events;
/// <summary>
/// Событие игры с возможностью передачи параметров
/// </summary>
[Obsolete("Use AbstractGameEventOptimized for better performance.")]
public class AbstractGameEvent : GameObject
{
    /// <summary>
    /// Логгер для вывода ошибок и информации
    /// </summary>
    public static ILogger? Logger { get; set; }

    /// <summary>
    /// Список действий, привязанных к событию
    /// </summary>
    
    [SerializableField("Events"), ShowInInspector]
    protected readonly List<EventAction> Events = [];

    /// <summary>
    /// Вызвать все привязанные действия с переданными параметрами
    /// </summary>
    /// <param name="values">Параметры для передачи действиям</param>
    protected void Invoke(params object?[]? values) => Events.ForEach(action => action.Invoke(values));
    /// <summary>
    /// Добавить действие к событию
    /// </summary>
    /// <param name="host">Объект-хост действия</param>
    /// <param name="info">Информация о методе действия</param>
    protected void Add(GameObject host, MethodInfo info) => 
        Events.Add(new EventAction(host, info.Name, GetMethodArgumentsTypes(info)));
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
    protected void Remove(GameObject host, MethodInfo info) => 
        Events.RemoveAll(action => action.Equals(host, info.Name, GetMethodArgumentsTypes(info)));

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
    /// Получить типы аргументов метода
    /// </summary>
    /// <param name="info">Информация о методе</param>
    /// <returns>Массив типов аргументов метода</returns>
    private static Type[] GetMethodArgumentsTypes(MethodInfo info) => 
        info.GetParameters().Select(parameterInfo => parameterInfo.ParameterType).ToArray();
    /// <summary>
    /// Представляет действие, привязанное к событию
    /// </summary>
    protected class EventAction
    {
        /// <summary>
        /// Объект-хост действия
        /// </summary>
        [SerializableField, ShowInInspector]
        private readonly GameObject _host;

        /// <summary>
        /// Имя метода действия
        /// </summary>
        [SerializableField, ShowInInspector]
        private readonly string _methodName;

        /// <summary>
        /// Типы аргументов метода действия
        /// </summary>
        [SerializableField, ShowInInspector]
        private readonly Type[]? _types;
        /// <summary>
        /// Инициализирует действие события
        /// </summary>
        private EventAction() {}
        /// <summary>
        /// Инициализирует действие события
        /// </summary>
        /// <param name="host">Объект-хост действия</param>
        /// <param name="methodName">Имя метода действия</param>
        /// <param name="types">Типы аргументов метода действия</param>
        public EventAction(GameObject host, string methodName, Type[]? types)
        {
            _host = host;
            _methodName = methodName;
            _types = types;
        }
        /// <summary>
        /// Вызвать действие с переданными параметрами
        /// </summary>
        /// <param name="values">Параметры для метода действия</param>
        public void Invoke(object?[]? values)
        {
            MethodInfo? info;
            if (_types != null)
            {
                if (values == null || _types.Length > values.Length)
                {
                    Logger?.Error("Values not match to method arguments!");
                    return;
                }
                for (var i = 0; i < _types.Length; i++)
                    if (values[i] != null && values[i]?.GetType() != _types[i])
                    {
                        Logger?.Error("Values not match to method arguments!");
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
            else Logger?.Error($"Method {_methodName} of {_host} not found!");
        }
        /// <summary>
        /// Проверяет равенство действия с переданными параметрами
        /// </summary>
        /// <param name="host">Объект-хост действия</param>
        /// <param name="methodName">Имя метода действия</param>
        /// <param name="types">Типы аргументов метода действия</param>
        /// <returns>True, если действия равны, иначе False</returns>
        public bool Equals(GameObject host, string methodName, Type[]? types)
        {
            if (_host.GUID != host.GUID) return false;
            if (_methodName != methodName) return false;
            if (_types == null && types == null) return true;
            if (_types == null || types == null) return false;
            return _types.SequenceEqual(types);
        }
        /// <summary>
        /// Проверяет равенство с другим действием
        /// </summary>
        /// <param name="other">Другое действие</param>
        /// <returns>True, если действия равны, иначе False</returns>
        protected bool Equals(EventAction other)
        {
            if (_host.GUID != other._host.GUID) return false;
            if (_methodName != other._methodName) return false;
            if (_types == null && other._types == null) return true;
            if (_types == null || other._types == null) return false;
            return _types.SequenceEqual(other._types);
        }
        /// <summary>
        /// Проверяет равенство с другим объектом
        /// </summary>
        /// <param name="obj">Другой объект</param>
        /// <returns>True, если объекты равны, иначе False</returns>
        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            return obj.GetType() == GetType() && Equals((EventAction)obj);
        }
        /// <summary>
        /// Возвращает хеш-код действия
        /// </summary>
        /// <returns>Хеш-код действия</returns>
        public override int GetHashCode() => 
            HashCode.Combine(_host.GUID, _methodName, _types);
    }
}