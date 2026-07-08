using System.Diagnostics.CodeAnalysis;

namespace IgdrasilEngine.Engine.Scripting;

/// <summary>
/// Интерфейс движка скриптинга
/// </summary>
/// <typeparam name="TResult">Тип возвращаемого значения скрипта</typeparam>
/// <typeparam name="TInterface">Тип интерфейса модуля</typeparam>
/// <typeparam name="TScript">Код скрипта</typeparam>
public interface IScriptEngine<TResult, TScript, TInterface> : IDisposable where TInterface : IModuleInterface
{
    /// <summary>
    /// Язык движка скриптинга
    /// </summary>
    public string LanguageName { get; }
    /// <summary>
    /// Компилирует скрипт и возвращает объект IScript<TResult/>
    /// </summary>
    /// <param name="script">Текст скрипта</param>
    /// <returns>Объект скрипта</returns>
    public IScript<TResult> Compile(TScript script);
    /// <summary>
    /// Выполняет скрипт и возвращает результат
    /// </summary>
    /// <param name="script">Текст скрипта</param>
    /// <returns>Результат выполнения скрипта</returns>
    public TResult Evaluate(TScript script);
    /// <summary>
    /// Выполняет скрипт без возвращаемого значения
    /// </summary>
    /// <param name="script">Текст скрипта</param>
    public void Execute(TScript script);
    
    /// <summary>
    /// Регистрирует модуль в скриптинговом движке
    /// </summary>
    /// <param name="module">Модуль для регистрации</param>
    public void RegisterModule(Module<TInterface> module);
    
    /// <summary>
    /// Устанавливает значение в скриптинговом движке по ключу
    /// </summary>
    /// <typeparam name="T">Тип значения</typeparam>
    /// <param name="key">Ключ</param>
    /// <param name="value">Значение</param>
    public void SetValue<T>(string key, T value);
    /// <summary>
    /// Удаляет значение из скриптингового движка по ключу
    /// </summary>
    /// <typeparam name="T">Тип значения</typeparam>
    /// <param name="key">Ключ</param>
    public void DeleteValue<T>(string key);
    /// <summary>
    /// Получает значение из скриптингового движка по имени
    /// </summary>
    /// <typeparam name="T">Тип значения</typeparam>
    /// <param name="name">Имя значения</param>
    /// <returns>Значение</returns>
    public T? GetValue<T>(string name);
    /// <summary>
    /// Пытается получить значение из скриптингового движка по имени
    /// </summary>
    /// <typeparam name="T">Тип значения</typeparam>
    /// <param name="name">Имя значения</param>
    /// <param name="value">Значение</param>
    /// <returns>Успешность получения значения</returns>
    public bool TryGetValue<T>(string name, [NotNullWhen(true)] out T? value);
    
    /// <summary>
    /// Асинхронно компилирует скрипт
    /// </summary>
    /// <param name="script">Текст скрипта</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Объект скрипта</returns>
    public Task<IScript<TResult>> CompileAsync(TScript script, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Асинхронно выполняет скрипт и возвращает результат
    /// </summary>
    /// <param name="script">Текст скрипта</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Результат выполнения скрипта</returns>
    public Task<TResult> EvaluateAsync(TScript script, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Асинхронно выполняет скрипт без возвращаемого значения
    /// </summary>
    /// <param name="script">Текст скрипта</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public Task ExecuteAsync(TScript script, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Пытается скомпилировать и выполнить скрипт
    /// </summary>
    /// <param name="script">Текст скрипта</param>
    /// <param name="result">Результат выполнения при успехе</param>
    /// <returns>true если скрипт успешно выполнен</returns>
    public bool TryEvaluate(TScript script, [NotNullWhen(true)] out TResult? result);
    
    /// <summary>
    /// Пытается скомпилировать и выполнить скрипт асинхронно
    /// </summary>
    /// <param name="script">Текст скрипта</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Кортеж (успех, результат)</returns>
    public Task<(bool Success, TResult? Result)> TryEvaluateAsync(TScript script, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Получает профилер движка
    /// </summary>
    public IScriptEngineProfiler? Profiler { get; }
    
    /// <summary>
    /// Получает кеш скриптов
    /// </summary>
    public IScriptCache<TResult>? Cache { get; }
    
    /// <summary>
    /// Получает отладчик скриптов
    /// </summary>
    public IScriptDebugger? Debugger { get; }
    
    /// <summary>
    /// Обновляет движок скриптинга (вызывается каждый кадр)
    /// </summary>
    /// <param name="deltaTime">Время, прошедшее с последнего обновления в секундах</param>
    public void Update(float deltaTime);
    
    /// <summary>
    /// Создает новый контекст выполнения для изоляции переменных
    /// </summary>
    /// <returns>Новый контекст выполнения</returns>
    public IScriptContext CreateContext();
    
    /// <summary>
    /// Удаляет контекст выполнения
    /// </summary>
    /// <param name="contextId">Идентификатор контекста</param>
    /// <returns>true если контекст был удален</returns>
    public bool RemoveContext(string contextId);
    
    /// <summary>
    /// Получает активный контекст выполнения
    /// </summary>
    /// <param name="contextId">Идентификатор контекста</param>
    /// <returns>Контекст или null если не найден</returns>
    public IScriptContext? GetContext(string contextId);
}