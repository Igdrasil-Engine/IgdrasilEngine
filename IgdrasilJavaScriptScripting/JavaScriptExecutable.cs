using System.Diagnostics.CodeAnalysis;
using Microsoft.ClearScript;
using Microsoft.ClearScript.V8;

namespace IgdrasilEngine.Engine.Scripting.JavaScript;

/// <summary>
/// Представляет исполняемый JavaScript скрипт.
/// </summary>
internal class JavaScriptExecutable : IScript<object>
{
    /// <summary>
    /// Движок V8 для выполнения скрипта.
    /// </summary>
    private readonly V8ScriptEngine _engine;
    /// <summary>
    /// Скомпилированный скрипт.
    /// </summary>
    private readonly V8Script _script;

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="JavaScriptExecutable"/>.
    /// </summary>
    /// <param name="engine">Движок V8 для выполнения скрипта.</param>
    /// <param name="script">JavaScript код скрипта.</param>
    internal JavaScriptExecutable(V8ScriptEngine engine, string script)
    {
        _engine = engine;
        _script = _engine.Compile(script);
    }
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="JavaScriptExecutable"/>.
    /// </summary>
    /// <param name="engine">Движок V8 для выполнения скрипта.</param>
    /// <param name="info">Информация о документе.</param>
    /// <param name="script">JavaScript код скрипта.</param>
    internal JavaScriptExecutable(V8ScriptEngine engine, DocumentInfo info, string script)
    {
        _engine = engine;
        _script = _engine.Compile(info, script);
    }

    /// <summary>
    /// Выполняет скрипт.
    /// </summary>
    public void Execute() => _engine.Execute(_script);
    /// <summary>
    /// Выполняет скрипт и возвращает результат.
    /// </summary>
    /// <returns>Результат выполнения скрипта.</returns>
    public object Evaluate() => _engine.Evaluate(_script);
    /// <summary>
    /// Устанавливает значение в глобальную область видимости скрипта.
    /// </summary>
    /// <typeparam name="T">Тип значения.</typeparam>
    /// <param name="name">Имя переменной.</param>
    /// <param name="value">Значение для установки.</param>
    public void SetValue<T>(string name, T value) => _engine.Script[name] = value;
    /// <summary>
    /// Удаляет значение из глобальной области видимости скрипта.
    /// </summary>
    /// <typeparam name="T">Тип значения.</typeparam>
    /// <param name="name">Имя переменной.</param>
    public void DeleteValue<T>(string name) => _engine.Script[name] = null;
    /// <summary>
    /// Получает значение из глобальной области видимости скрипта.
    /// </summary>
    /// <typeparam name="T">Тип значения.</typeparam>
    /// <param name="name">Имя переменной.</param>
    /// <returns>Значение переменной или значение по умолчанию, если переменная не найдена.</returns>
    public T? GetValue<T>(string name) => _engine.Script[name] is T value ? value : default;
    /// <summary>
    /// Пытается получить значение из глобальной области видимости скрипта.
    /// </summary>
    /// <typeparam name="T">Тип значения.</typeparam>
    /// <param name="name">Имя переменной.</param>
    /// <param name="value">Значение переменной.</param>
    /// <returns>True, если значение было успешно получено; в противном случае false.</returns>
    public bool TryGetValue<T>(string name, [NotNullWhen(true)] out T? value)
    {
        if (_engine.Script[name] is T val)
        {
            value = val;
            return true;
        }
        value = default;
        return false;
    }
    
    /// <summary>
    /// Асинхронно выполняет скрипт.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Задача, представляющая асинхронное выполнение скрипта.</returns>
    public Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        Execute();
        return Task.CompletedTask;
    }
    /// <summary>
    /// Асинхронно выполняет скрипт и возвращает результат.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Задача, представляющая асинхронное выполнение скрипта с результатом.</returns>
    public Task<object> EvaluateAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(Evaluate());

    public void Dispose() => _script.Dispose();
}