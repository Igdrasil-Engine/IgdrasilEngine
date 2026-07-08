using System.Diagnostics.CodeAnalysis;
using IgdrasilEngine.Engine.Scripting.Contexts;

namespace IgdrasilEngine.Engine.Scripting.Lua;

/// <summary>
/// Lua скриптовый движок на основе NLua.
/// Предоставляет полную поддержку Lua 5.2+ с интеграцией C# классов и модулей.
/// </summary>
/// <remarks>
/// Возвращаемый тип <c>object[]</c> используется потому что Lua может возвращать несколько значений.
/// Каждый экземпляр LuaEngine должен использоваться только в одном потоке.
/// </remarks>
/// <example>
/// <code>
/// var engine = new LuaEngine();
/// var result = engine.Evaluate("return 2 + 2");
/// Console.WriteLine(result[0]); // 4
/// </code>
/// </example>
public class LuaEngine : IScriptEngine<object[], string, LuaModuleInterface>
{
    private readonly NLua.Lua _lua = new();
    private readonly ResourceRequire _require = new();

    /// <summary>
    /// Язык движка скриптинга
    /// </summary>
    public string LanguageName => "Lua";
    /// <summary>
    /// Создает новый экземпляр Lua движка с настройками по умолчанию.
    /// </summary>
    public LuaEngine() => _require.Register(_lua);

    /// <summary>
    /// Вычисляет Lua выражение и возвращает результат.
    /// </summary>
    /// <param name="script">Lua код для выполнения.</param>
    /// <returns>Массив возвращаемых значений (Lua может возвращать несколько значений).</returns>
    /// <exception cref="ScriptCompilationException">Если скрипт содержит синтаксические ошибки.</exception>
    /// <exception cref="ScriptExecutionException">Если произошла ошибка во время выполнения.</exception>
    public object[] Evaluate(string script) => _lua.DoString(script);
    
    /// <summary>
    /// Выполняет Lua скрипт без возврата значения.
    /// </summary>
    /// <param name="script">Lua код для выполнения.</param>
    /// <exception cref="ScriptCompilationException">Если скрипт содержит синтаксические ошибки.</exception>
    /// <exception cref="ScriptExecutionException">Если произошла ошибка во время выполнения.</exception>
    public void Execute(string script) => Evaluate(script);

    /// <summary>
    /// Регистрирует модуль для использования через <c>require()</c> в Lua.
    /// </summary>
    /// <param name="module">Модуль для регистрации.</param>
    public void RegisterModule(Module<LuaModuleInterface> module) => 
        _require.RegisterModule(_lua, module);

    /// <summary>
    /// Удаляет зарегистрированный модуль.
    /// </summary>
    /// <param name="module">Модуль для удаления.</param>
    public void UnregisterModule(Module<LuaModuleInterface> module) =>
        _require.UnregisterModule(_lua, module);

    /// <summary>
    /// Устанавливает глобальную переменную в Lua.
    /// </summary>
    /// <typeparam name="T">Тип значения.</typeparam>
    /// <param name="name">Имя переменной.</param>
    /// <param name="value">Значение для установки.</param>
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
    /// <typeparam name="T">Ожидаемый тип значения.</typeparam>
    /// <param name="name">Имя переменной.</param>
    /// <returns>Значение переменной или default если тип не совпадает.</returns>
    public T? GetValue<T>(string name) => _lua[name] is T ? (T)_lua[name] : default;

    /// <summary>
    /// Пытается получить значение глобальной переменной из Lua.
    /// </summary>
    /// <typeparam name="T">Ожидаемый тип значения.</typeparam>
    /// <param name="name">Имя переменной.</param>
    /// <param name="value">Выходной параметр для значения.</param>
    /// <returns><c>true</c> если переменная существует и имеет правильный тип, иначе <c>false</c>.</returns>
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
    /// Компилирует Lua скрипт для повторного использования.
    /// </summary>
    /// <param name="script">Lua код для компиляции.</param>
    /// <returns>Скомпилированный скрипт.</returns>
    /// <exception cref="ScriptCompilationException">Если скрипт содержит синтаксические ошибки.</exception>
    public IScript<object[]> Compile(string script) => new LuaScript(script, _lua.State);

    /// <summary>
    /// Асинхронно компилирует Lua скрипт для повторного использования.
    /// </summary>
    /// <param name="script">Lua код для компиляции.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, возвращающая скомпилированный скрипт.</returns>
    public Task<IScript<object[]>> CompileAsync(string script, CancellationToken cancellationToken = default) =>
        Task.FromResult(Compile(script));

    /// <summary>
    /// Асинхронно вычисляет Lua выражение и возвращает результат.
    /// </summary>
    /// <param name="script">Lua код для выполнения.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, возвращающая массив результатов.</returns>
    public Task<object[]> EvaluateAsync(string script, CancellationToken cancellationToken = default) =>
        Task.FromResult(Evaluate(script));

    /// <summary>
    /// Асинхронно выполняет Lua скрипт без возврата значения.
    /// </summary>
    /// <param name="script">Lua код для выполнения.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    public Task ExecuteAsync(string script, CancellationToken cancellationToken = default)
    {
        Execute(script);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Пытается вычислить Lua выражение без генерации исключений.
    /// </summary>
    /// <param name="script">Lua код для выполнения.</param>
    /// <param name="result">Выходной параметр для результата.</param>
    /// <returns><c>true</c> если выполнение успешно, иначе <c>false</c>.</returns>
    public bool TryEvaluate(string script, [NotNullWhen(true)] out object[]? result)
    {
        try
        {
            result = Evaluate(script);
            return true;
        }
        catch
        {
            result = null;
            return false;
        }
    }
    /// <summary>
    /// Асинхронно пытается вычислить Lua выражение без генерации исключений.
    /// </summary>
    /// <param name="script">Lua код для выполнения.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Кортеж, содержащий результат выполнения и флаг успешности.</returns>
    public async Task<(bool Success, object[]? Result)> TryEvaluateAsync(string script, CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await EvaluateAsync(script, cancellationToken);
            return (true, result);
        }
        catch
        {
            return (false, null);
        }
    }
    /// <summary>
    /// Профайлер скриптового движка (не реализован).
    /// </summary>
    public IScriptEngineProfiler? Profiler => null;
    /// <summary>
    /// Кэш скриптового движка (не реализован).
    /// </summary>
    public IScriptCache<object[]>? Cache => null;
    /// <summary>
    /// Отладчик скриптового движка (не реализован).
    /// </summary>
    public IScriptDebugger? Debugger => null;

    /// <summary>
    /// Обновляет состояние скриптового движка (не реализован).
    /// </summary>
    /// <param name="deltaTime">Время, прошедшее с последнего обновления.</param>
    public void Update(float deltaTime) { }

    /// <summary>
    /// Создает новый контекст выполнения скриптов.
    /// </summary>
    /// <returns>Новый контекст выполнения скриптов.</returns>
    public IScriptContext CreateContext() => new DefaultScriptContext();

    /// <summary>
    /// Удаляет контекст выполнения скриптов.
    /// </summary>
    /// <param name="contextId">Идентификатор контекста.</param>
    /// <returns>Возвращает <c>true</c>, если контекст успешно удален, иначе <c>false</c>.</returns>
    public bool RemoveContext(string contextId) => true;
    /// <summary>
    /// Получает контекст выполнения скриптов по идентификатору (не реализован).
    /// </summary>
    /// <param name="contextId">Идентификатор контекста.</param>
    /// <returns>Контекст выполнения скриптов или <c>null</c>, если контекст не найден.</returns>
    public IScriptContext? GetContext(string contextId) => null;

    /// <summary>
    /// Освобождает ресурсы, используемые скриптовым движком.
    /// </summary>
    public void Dispose() {
        _lua.Dispose();
        GC.SuppressFinalize(this);
    }
}