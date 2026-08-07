using System.Diagnostics.CodeAnalysis;
using IgdrasilEngine.Engine.Scripting.Contexts;
using Microsoft.ClearScript;
using Microsoft.ClearScript.JavaScript;
using Microsoft.ClearScript.V8;

namespace IgdrasilEngine.Engine.Scripting.JavaScript;

/// <summary>
/// JavaScript скриптовый движок на основе ClearScript и V8.
/// Предоставляет полную поддержку JavaScript с интеграцией C# классов и модулей.
/// </summary>
public class JavaScriptEngine : IScriptEngine<object, string, JavaScriptModuleInterface>
{
    /// <summary>
    /// Язык движка скриптинга
    /// </summary>
    public string LanguageName => "JavaScript";
    /// <summary>
    /// Основной экземпляр V8 скриптового движка.
    /// </summary>
    private readonly V8ScriptEngine _engine;
    /// <summary>
    /// Флаг, указывающий, запущен ли движок в режиме отладки.
    /// </summary>
    public bool IsDebug { get; }
    /// <summary>
    /// Создает новый экземпляр JavaScript движка с настройками по умолчанию.
    /// </summary>
    /// <param name="name">Имя движка.</param>
    public JavaScriptEngine(string name)
    {
        _engine = new V8ScriptEngine(nameof(name), V8ScriptEngineFlags.EnableTaskPromiseConversion);
        LoadDefaultSettings();
    }
    /// <summary>
    /// Создает новый экземпляр JavaScript движка с заданными ограничениями.
    /// </summary>
    /// <param name="name">Имя движка.</param>
    /// <param name="constraints">Ограничения для V8 runtime.</param>
    public JavaScriptEngine(string name, V8RuntimeConstraints constraints)
    {
        _engine = new V8ScriptEngine(name, constraints, V8ScriptEngineFlags.EnableTaskPromiseConversion);
        LoadDefaultSettings();
    }
    /// <summary>
    /// Создает новый экземпляр JavaScript движка с заданными флагами.
    /// </summary>
    /// <param name="name">Имя движка.</param>
    /// <param name="constraints">Ограничения для V8 runtime.</param>
    /// <param name="flags">Флаги для V8 скриптового движка.</param>
    public JavaScriptEngine(string name, V8RuntimeConstraints constraints, V8ScriptEngineFlags flags)
    {
        if ((flags & V8ScriptEngineFlags.EnableDebugging) == V8ScriptEngineFlags.EnableDebugging) IsDebug = true;
        _engine = new V8ScriptEngine(name, constraints, flags | V8ScriptEngineFlags.EnableTaskPromiseConversion);
        LoadDefaultSettings();
    }
    /// <summary>
    /// Создает новый экземпляр JavaScript движка с заданными флагами и портом отладки.
    /// </summary>
    /// <param name="name">Имя движка.</param>
    /// <param name="constraints">Ограничения для V8 runtime.</param>
    /// <param name="flags">Флаги для V8 скриптового движка.</param>
    /// <param name="debugPort">Порт для отладки.</param>
    public JavaScriptEngine(string name, V8RuntimeConstraints constraints, V8ScriptEngineFlags flags, int debugPort)
    {
        if ((flags & V8ScriptEngineFlags.EnableDebugging) == V8ScriptEngineFlags.EnableDebugging) IsDebug = true;
        _engine = new V8ScriptEngine(name, constraints, flags | V8ScriptEngineFlags.EnableTaskPromiseConversion, debugPort);
        LoadDefaultSettings();
    }
    /// <summary>
    /// Создает новый экземпляр JavaScript движка с заданными флагами.
    /// </summary>
    /// <param name="name">Имя движка.</param>
    /// <param name="flags">Флаги для V8 скриптового движка.</param>
    public JavaScriptEngine(string name, V8ScriptEngineFlags flags)
    {
        if ((flags & V8ScriptEngineFlags.EnableDebugging) == V8ScriptEngineFlags.EnableDebugging) IsDebug = true;
        _engine = new V8ScriptEngine(name, flags | V8ScriptEngineFlags.EnableTaskPromiseConversion);
        LoadDefaultSettings();
    }
    /// <summary>
    /// Создает новый экземпляр JavaScript движка с заданными флагами и портом отладки.
    /// </summary>
    /// <param name="name">Имя движка.</param>
    /// <param name="flags">Флаги для V8 скриптового движка.</param>
    /// <param name="debugPort">Порт для отладки.</param>
    public JavaScriptEngine(string name, V8ScriptEngineFlags flags, int debugPort)
    {
        if ((flags & V8ScriptEngineFlags.EnableDebugging) == V8ScriptEngineFlags.EnableDebugging) IsDebug = true;
        _engine = new V8ScriptEngine(name, flags | V8ScriptEngineFlags.EnableTaskPromiseConversion, debugPort);
        LoadDefaultSettings();
    }
    /// <summary>
    /// Настройки документации скриптового движка.
    /// </summary>
    public DocumentSettings DocumentSettings => _engine.DocumentSettings;
    /// <summary>
    /// Получает стек вызовов текущего скрипта.
    /// </summary>
    public string StackTrace => _engine.GetStackTrace();
    /// <summary>
    /// Загружает настройки по умолчанию для движка.
    /// </summary>
    private void LoadDefaultSettings()
    {
        Global.global = Global;
        DocumentSettings.AccessFlags = DocumentAccessFlags.EnableAllLoading;
        DocumentSettings.SearchPath = $";{Directory.GetCurrentDirectory()}";
        // _engine.AddHostObject("console", new Console(this));
        // Path.Initialize(_engine);
        // Encoding.Initialize(_engine);
        // Encryption.Initialize(_engine);
        // Compression.Initialize(_engine);
        // Filesystem.Initialize(_engine);
        // FilesystemAsync.Initialize(_engine);
    }
    /// <summary>
    /// Глобальный объект JavaScript движка.
    /// </summary>
    public dynamic Global => _engine.Global;

    /// <summary>
    /// Вычисляет JavaScript выражение и возвращает результат.
    /// </summary>
    /// <param name="script">JavaScript выражение для вычисления.</param>
    /// <returns>Результат вычисления выражения.</returns>
    public object Evaluate(string script) => _engine.Evaluate(script);
    /// <summary>
    /// Вычисляет JavaScript выражение с информацией о документе и возвращает результат.
    /// </summary>
    /// <param name="info">Информация о документе.</param>
    /// <param name="script">JavaScript выражение для вычисления.</param>
    /// <returns>Результат вычисления выражения.</returns>
    public object Evaluate(DocumentInfo info, string script) => _engine.Evaluate(info, script);
    /// <summary>
    /// Выполняет JavaScript скрипт без возврата значения.
    /// </summary>
    /// <param name="script">JavaScript скрипт для выполнения.</param>
    public void Execute(string script) => _engine.Execute(script);
    /// <summary>
    /// Выполняет JavaScript скрипт с информацией о документе без возврата значения.
    /// </summary>
    /// <param name="info">Информация о документе.</param>
    /// <param name="script">JavaScript скрипт для выполнения.</param>
    public void Execute(DocumentInfo info, string script) => _engine.Execute(info, script);
    /// <summary>
    /// Регистрирует модуль для использования через <c>import</c> в JavaScript.
    /// </summary>
    /// <param name="module">Модуль для регистрации.</param>
    public void RegisterModule(Module<JavaScriptModuleInterface> module)
    {
        var moduleInterface = new JavaScriptModuleInterface(
            type => type.ToHostType(_engine)
        );
        module.Initialize(moduleInterface);
        _engine.DocumentSettings.AddSystemDocument(
            module.Name,
            ModuleCategory.Standard,
            moduleInterface.Generator,
            moduleInterface.Context
        );
    }

    /// <summary>
    /// Устанавливает глобальную переменную в JavaScript.
    /// </summary>
    /// <typeparam name="T">Тип значения.</typeparam>
    /// <param name="name">Имя глобальной переменной.</param>
    /// <param name="value">Значение для установки.</param>
    public void SetValue<T>(string name, T value) => _engine.Global[name] = value;

    /// <summary>
    /// Удаляет глобальную переменную из JavaScript (устанавливает в undefined).
    /// </summary>
    /// <typeparam name="T">Тип значения.</typeparam>
    /// <param name="name">Имя глобальной переменной.</param>
    public void DeleteValue<T>(string name) => _engine.Global[name] = null;
    /// <summary>
    /// Получает значение глобальной переменной из JavaScript.
    /// </summary>
    /// <typeparam name="T">Ожидаемый тип значения.</typeparam>
    /// <param name="name">Имя глобальной переменной.</param>
    /// <returns>Значение глобальной переменной или default если тип не совпадает.</returns>
    public T? GetValue<T>(string name) => _engine.Global[name] is T value ? value : default;
    /// <summary>
    /// Пытается получить значение глобальной переменной из JavaScript.
    /// </summary>
    /// <typeparam name="T">Ожидаемый тип значения.</typeparam>
    /// <param name="name">Имя глобальной переменной.</param>
    /// <param name="value">Переменная для сохранения значения.</param>
    /// <returns>True если значение получено и тип совпадает, иначе false.</returns>
    public bool TryGetValue<T>(string name, [NotNullWhen(true)] out T? value)
    {
        if (_engine.Global[name] is T val)
        {
            value = val;
            return true;
        }
        value = default;
        return false;
    }

    /// <summary>
    /// Компилирует JavaScript скрипт в исполняемый объект.
    /// </summary>
    /// <param name="script">JavaScript скрипт для компиляции.</param>
    /// <returns>Исполняемый объект скрипта.</returns>
    public IScript<object> Compile(string script) => new JavaScriptExecutable(_engine, script);
    /// <summary>
    /// Компилирует JavaScript скрипт с информацией о документе в исполняемый объект.
    /// </summary>
    /// <param name="info">Информация о документе.</param>
    /// <param name="script">JavaScript скрипт для компиляции.</param>
    /// <returns>Исполняемый объект скрипта.</returns>
    public IScript<object> Compile(DocumentInfo info, string script) =>  new JavaScriptExecutable(_engine, info, script);
    /// <summary>
    /// Асинхронно компилирует JavaScript скрипт в исполняемый объект.
    /// </summary>
    /// <param name="script">JavaScript скрипт для компиляции.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, представляющая асинхронную операцию компиляции.</returns>
    public Task<IScript<object>> CompileAsync(string script, CancellationToken cancellationToken = default) =>
        Task.FromResult(Compile(script));
    /// <summary>
    /// Асинхронно компилирует JavaScript скрипт с информацией о документе в исполняемый объект.
    /// </summary>
    /// <param name="script">JavaScript скрипт для компиляции.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, представляющая асинхронную операцию компиляции.</returns>
    public Task<object> EvaluateAsync(string script, CancellationToken cancellationToken = default) =>
        Task.FromResult(Evaluate(script));
    /// <summary>
    /// Асинхронно выполняет JavaScript скрипт без возврата значения.
    /// </summary>
    /// <param name="script">JavaScript скрипт для выполнения.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, представляющая асинхронную операцию выполнения.</returns>
    public Task ExecuteAsync(string script, CancellationToken cancellationToken = default)
    {
        Execute(script);
        return Task.CompletedTask;
    }
    /// <summary>
    /// Пытается вычислить JavaScript выражение и вернуть результат.
    /// </summary>
    /// <param name="script">JavaScript выражение для вычисления.</param>
    /// <param name="result">Переменная для сохранения результата.</param>
    /// <returns>True если вычисление прошло успешно, иначе false.</returns>
    public bool TryEvaluate(string script, [NotNullWhen(true)] out object? result)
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
    /// Асинхронно пытается вычислить JavaScript выражение и вернуть результат.
    /// </summary>
    /// <param name="script">JavaScript выражение для вычисления.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Кортеж, содержащий информацию об успешности операции и результат вычисления.</returns>
    public async Task<(bool Success, object? Result)> TryEvaluateAsync(string script, CancellationToken cancellationToken = default)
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
    public IScriptCache<object>? Cache => null;
    /// <summary>
    /// Отладчик скриптового движка (не реализован).
    /// </summary>
    public IScriptDebugger? Debugger => null;

    /// <summary>
    /// Обновляет состояние скриптового движка.
    /// </summary>
    /// <param name="deltaTime">Время, прошедшее с последнего обновления, в секундах.</param>
    public void Update(float deltaTime) { }

    /// <summary>
    /// Создает новый контекст выполнения скриптов.
    /// </summary>
    /// <returns>Новый контекст выполнения скриптов.</returns>
    public IScriptContext CreateContext() => new DefaultScriptContext();

    /// <summary>
    /// Удаляет контекст выполнения скриптов по его идентификатору.
    /// </summary>
    /// <param name="contextId">Идентификатор контекста выполнения скриптов.</param>
    /// <returns>True если контекст был успешно удален, иначе false.</returns>
    public bool RemoveContext(string contextId) => true;
    /// <summary>
    /// Получает контекст выполнения скриптов по его идентификатору.
    /// </summary>
    /// <param name="contextId">Идентификатор контекста выполнения скриптов.</param>
    /// <returns>Контекст выполнения скриптов если найден, иначе null.</returns>
    public IScriptContext? GetContext(string contextId) => null;
    /// <summary>
    /// Освобождает ресурсы, используемые скриптовым движком.
    /// </summary>
    public void Dispose() {
        _engine.Dispose();
        GC.SuppressFinalize(this);
    }
}
