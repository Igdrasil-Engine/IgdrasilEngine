using System.Diagnostics.CodeAnalysis;
using NLua;

namespace IgdrasilEngine.Engine.Scripting.Lua;

/// <summary>
/// Представляет скомпилированный Lua скрипт, готовый к выполнению.
/// </summary>
public class LuaScript : IScript<object[]>
{
    /// <summary>
    /// Экземпляр NLua Lua для выполнения скрипта.
    /// </summary>
    private readonly NLua.Lua _lua;
    /// <summary>
    /// Скомпилированная функция Lua.
    /// </summary>
    private readonly LuaFunction _func;
    /// <summary>
    /// Создает новый экземпляр LuaScript с заданным скриптом и глобальным контекстом.
    /// </summary>
    /// <param name="script">Текст Lua скрипта для компиляции.</param>
    /// <param name="global">Глобальный контекст Lua.</param>
    public LuaScript(string script, KeraLua.Lua global)
    {
        _lua = new NLua.Lua(global);
        _func = _lua.LoadString(script, "script");
    }
    /// <summary>
    /// Выполняет скомпилированный Lua скрипт и возвращает результат.
    /// </summary>
    /// <returns>Результат выполнения скрипта.</returns>
    public object[] Evaluate() => _func.Call();
    /// <summary>
    /// Выполняет скомпилированный Lua скрипт без возврата значения.
    /// </summary>
    public void Execute() => Evaluate();

    /// <summary>
    /// Устанавливает значение в глобальном контексте Lua.
    /// </summary>
    /// <typeparam name="T">Тип значения.</typeparam>
    /// <param name="name">Имя переменной.</param>
    /// <param name="value">Значение переменной.</param>
    public void SetValue<T>(string name, T value) => _lua[name] = value;

    /// <summary>
    /// Удаляет глобальную переменную из Lua (устанавливает в nil).
    /// </summary>
    /// <typeparam name="T">Тип значения.</typeparam>
    /// <param name="name">Имя переменной.</param>
    public void DeleteValue<T>(string name) => _lua[name] = null;

    /// <summary>
    /// Получает значение глобальной переменной из Lua.
    /// </summary>
    /// <typeparam name="T">Тип значения.</typeparam>
    /// <param name="name">Имя переменной.</param>
    /// <returns>Значение переменной или значение по умолчанию, если переменная не существует или имеет другой тип.</returns>
    public T? GetValue<T>(string name) => _lua[name] is T ? (T)_lua[name] : default;

    /// <summary>
    /// Пытается получить значение глобальной переменной из Lua.
    /// </summary>
    /// <typeparam name="T">Тип значения.</typeparam>
    /// <param name="name">Имя переменной.</param>
    /// <param name="value">Значение переменной.</param>
    /// <returns>True, если значение успешно получено и имеет правильный тип; иначе false.</returns>
    public bool TryGetValue<T>(string name, [NotNullWhen(true)] out T? value)
    {
        if (_lua[name] is T val)
        {
            value = val;
            return true;
        }
        value = default;
        return false;
    }

    /// <summary>
    /// Асинхронно выполняет скомпилированный Lua скрипт.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    public Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        Execute();
        return Task.CompletedTask;
    }

    /// <summary>
    /// Асинхронно выполняет скомпилированный Lua скрипт и возвращает результат.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Задача, представляющая асинхронную операцию с результатом выполнения скрипта.</returns>
    public Task<object[]> EvaluateAsync(CancellationToken cancellationToken = default) => 
        Task.FromResult(Evaluate());

    /// <summary>
    /// Освобождает ресурсы, используемые LuaScript.
    /// </summary>
    public void Dispose()
    {
        _lua.Dispose();
        _func.Dispose();
        GC.SuppressFinalize(this);
    }
}