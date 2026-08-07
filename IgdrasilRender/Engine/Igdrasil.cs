using System.IO.Compression;
using System.Text;
using System.Web;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.ECS.Events;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Loaders;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shaders;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.Runtime.ResourceManagement;
using IgdrasilEngine.Engine.Runtime.Task;
using IgdrasilEngine.Engine.Utils;
using IgdrasilLogging.Engine.Logging;
using WindowOptions = IgdrasilEngine.Engine.Graphics.WindowOptions;

namespace IgdrasilEngine.Engine;
/// <summary>
/// Класс для инициализации и управления основными подсистемами движка Igdrasil
/// </summary>
public static class Igdrasil
{
    /// <summary>
    /// Менеджер ассетов движка
    /// </summary>
    public static IAssetManager AssetManager { get; private set; } = new StaticAssetManager();
    /// <summary>
    /// Главное окно движка
    /// </summary>
    public static GameWindow? Window { get; private set; }
    /// <summary>
    /// Контекст рендеринга главного окна
    /// </summary>
    public static IRenderContext? Context => Window?.Context;
    /// <summary>
    /// Список графических загрузчиков (шейдеры, текстуры и т.д.), для внутреннего использования
    /// </summary>
    internal static readonly List<GraphicsLoadingTask> GraphicsLoadersWritable = [];
    /// <summary>
    /// Список графических загрузчиков (шейдеры, текстуры и т.д.)
    /// </summary>
    public static IReadOnlyList<GraphicsLoadingTask> GraphicsLoaders => GraphicsLoadersWritable;

    /// <summary>
    /// Буфер логов для отчетов об ошибках
    /// </summary>
    private static readonly StringBuilder LogBuffer = new();
    /// <summary>
    /// Контекст логгера движка
    /// </summary>
    private static readonly LoggingContext LoggingContext = new(
        Console.Out,
        new StringWriter(LogBuffer)
    );
    /// <summary>
    /// Уровень логирования движка
    /// </summary>
    public static LoggingLevel LogLevel
    {
        get => LoggingContext.Level;
        set => LoggingContext.Level = value;
    }

    /// <summary>
    /// Список тегов логгера, исключенных из логирования
    /// </summary>
    public static HashSet<string> ExcludedLoggerTags { get; } = [];
    
    /// <summary>
    /// Логгер движка
    /// </summary>
    internal static readonly ILogger Logger = GetLogger("Igdrasil Engine");
    
    /// <summary>
    /// Инициализация статического класса Igdrasil
    /// </summary>
    static Igdrasil()
    {
        Thread.CurrentThread.Name = "Engine Init Worker";
        ResourceHelper.Logger = Logger;
#pragma warning disable CS0618 // Type or member is obsolete
        // Backward compatibility for ECS events
        AbstractGameEvent.Logger = Logger;
#pragma warning restore CS0618 // Type or member is obsolete
        AbstractGameEventOptimized.Logger = Logger;
    }
    /// <summary>
    /// Модифицирует контекст логгера движка, добавляя новые писатели
    /// </summary>
    /// <param name="writers">Новые писатели для добавления в контекст логгера</param>
    public static void ModifyLoggerContext(params TextWriter[] writers)
    {
        foreach (var textWriter in writers)
            LoggingContext.AddWriter(textWriter);
    }
    /// <summary>
    /// Получает логгер с заданным тегом
    /// </summary>
    /// <param name="tag">Тег для логгера</param>
    /// <returns>Логгер с заданным тегом</returns>
    public static ILogger GetLogger(string tag)
    {
        return ExcludedLoggerTags.Contains(tag) 
            ? LoggerFactory.NullLogger 
            : LoggerFactory.CreateLogger(tag, LoggingContext);
    }

    /// <summary>
    /// Движки, поддерживающие многопоточный рендеринг
    /// </summary>
    private static readonly string[] MultiThreadedEngines = ["Vulkan", "Direct3D12"];
    /// <summary>
    /// Инициализирует главное окно движка с заданными опциями
    /// </summary>
    /// <param name="options">Опции для создания окна</param>
    /// <param name="renderThreads">Количество потоков рендеринга</param>
    /// <param name="onlyLatestLog">Использовать только последний лог</param>
    public static void InitializeWindow(WindowOptions options, int renderThreads = 4, bool onlyLatestLog = true)
    {
        InitializeLogger(onlyLatestLog);
        TaskManager.Initialize(GetLogger, MultiThreadedEngines.Contains(options.Engine), renderThreads);
        Window = new GameWindow(options);
        Logger.Info("Window initialized!");
    }
    /// <summary>
    /// Инициализирует движок без создания окна (для серверных приложений и т.д.)
    /// </summary>
    /// <param name="onlyLatestLog">Использовать только последний лог</param>
    public static void InitializeWithoutWindow(bool onlyLatestLog = true)
    {
        InitializeLogger(onlyLatestLog);
        TaskManager.Initialize(GetLogger);
    }
    /// <summary>
    /// Инициализирует логгер движка
    /// </summary>
    /// <param name="onlyLatest">Использовать только последний лог</param>
    private static void InitializeLogger(bool onlyLatest = true)
    {
        Directory.CreateDirectory("logs");
        if (onlyLatest)
        {
            // Create or overwrite latest log file
            LoggingContext.AddWriter(new StreamWriter(new FileStream(
                "logs/latest.log", 
                FileMode.Create, FileAccess.Write
            )));
            return;
        }
        
        // Archive old logs if more than 25 exist
        var logFiles = Directory.GetFiles("logs/");
        if (logFiles.Length >= 25)
        {
            var archive = ZipFile.Open($"logs/archive_{DateTime.Now:dd-MM-yyyy HHmmss}.zip", ZipArchiveMode.Create);
            foreach (var logFile in logFiles)
            {
                archive.CreateEntryFromFile(logFile, Path.GetFileName(logFile));
                File.Delete(logFile);
            }
        }
        // Create new log file
        LoggingContext.AddWriter(new StreamWriter(new FileStream(
            $"logs/{DateTime.Now:dd-MM-yyyy HHmmss}.log", 
            FileMode.CreateNew, FileAccess.Write
        )));
    }

    /// <summary>
    /// Изменяет менеджер ассетов движка
    /// </summary>
    /// <param name="assetManager">Новый менеджер ассетов</param>
    public static void ChangeAssetManager(IAssetManager assetManager)
    {
        AssetManager = assetManager;
        Logger.Info("Asset manager changed to {0}!", assetManager.GetType().Name);
    }

    /// <summary>
    /// Запускает главный цикл движка
    /// </summary>
    /// <param name="hideConsole">Скрыть консольное окно</param>
    /// <param name="sendExceptions">Отправлять исключения на удалённый сервер разработчиков движка с целью улучшения качества</param>
    public static void Start(bool hideConsole = true, bool sendExceptions = 
#if DEBUG
        true // Debug version is early testing, send exceptions by default
#else
        false // Release version, do not send exceptions by default
#endif
    )
    {
        if (hideConsole) CLI.Hide();
        
        if (sendExceptions)
        {
            AppDomain.CurrentDomain.UnhandledException += (_, args) => ReportExceptions((Exception) args.ExceptionObject);
            TaskScheduler.UnobservedTaskException += (_, args) => ReportExceptions(args.Exception);
            Logger.Info("Exception auto reporter connected!");
        }
        AppDomain.CurrentDomain.UnhandledException += (_, args) => LogExceptionsAndExit((Exception) args.ExceptionObject);
        TaskScheduler.UnobservedTaskException += (_, args) => LogExceptionsAndExit(args.Exception);
        Logger.Info("Exception logger connected!");
        
        if (Window == null)
        {
            Logger.Warning("Window not initialized!");
            return;
        }
        Window.Update += delta =>
        {
            // SceneManager.Current?.Update((float)delta);
            OnUpdate?.Invoke((float)delta);
            TaskManager.Wait();
            // InputSystem.UpdateSystem();
            OnAfterUpdate?.Invoke();
        };
        Window.Closing += () =>
        {
            // SceneManager.Clear();
            OnClose?.Invoke();
            TaskManager.Shutdown();
            AssetManager.Clear();
        };
        Window.OnLoad += () =>
        {
            // SceneManager.Initialize();
            OnLoad?.Invoke();
        };
        Logger.Info("Ad astra abyssosque!");
        Window.Run();
    }
    /// <summary>
    /// Логирует исключение и завершает работу приложения
    /// </summary>
    /// <param name="exception">Исключение для логирования</param>
    private static void LogExceptionsAndExit(Exception exception)
    {
        Logger.Fatal("Uncaught exception: {0}", exception);
        Environment.Exit(-1);
    }
    /// <summary>
    /// Отправляет отчет об исключении на удалённый сервер разработчиков движка
    /// </summary>
    /// <param name="exception">Исключение для отправки</param>
    private static void ReportExceptions(Exception exception)
    {
        if (exception.TargetSite?.ReflectedType?.Namespace?.StartsWith("Igdrasil") is not true)
        {
            LogExceptionsAndExit(exception);
            return;
        }

        var str = new StringBuilder();
        str.AppendLine("# Exception:");
        str.AppendLine("```");
        str.AppendLine(exception.ToString());
        str.AppendLine("```");
        
        str.AppendLine("# Engine State:");
        str.Append("## Engine Initialized: ").AppendLine(Window != null ? "True" : "False");
        str.Append("## Render Engine: ").AppendLine(Window?.Engine);
        
        str.AppendLine("# Asset Manager:");
        AssetManager.CreateExceptionDump(str);
        
        str.AppendLine("## Loaders: ");
        foreach (var loader in GraphicsLoadersWritable)
            str.Append("* ").Append(loader.GetType().FullName ?? loader.GetType().Name)
                .Append(" - ").AppendLine(loader.Loaded ? "Loaded" : "Not Loaded");
        OnException?.Invoke(str);

        List<string> tags = ["Bug", "Auto Reported"];
        if (exception is IgdrasilException e)
        {
            e.WriteAdditionalData(str);
            tags.AddRange(e.AdditionalTags);
        }
        str.AppendLine("# Log:").AppendLine(LogBuffer.ToString());
        
        HttpClient client = new();
        client.DefaultRequestHeaders.Accept.ParseAdd("*/*");
        client.DefaultRequestHeaders.UserAgent.ParseAdd("Igdrasil Engine/1.0.0");
        var post = client.PostAsync(
            "https://issues.igdrasil-project.ru/engine/send",
            new StringContent(
                $$"""
                  {
                      "title": "Auto reported bug {{Guid.NewGuid()}}",
                      "body": "{{HttpUtility.JavaScriptStringEncode(str.ToString())}}",
                      "labels": {{JsonUtils.Serialize(tags,  true)}}
                  }
                  """,
                Encoding.UTF8,
                "application/json"
            )
        );
        post.Wait();
        Logger.Info($"Uncaught exception sent status: {post is { IsCompletedSuccessfully: true, Result.IsSuccessStatusCode: true }}");
        Logger.Info($"Response: {post.Result.ReasonPhrase}");
        Logger.Info("Message sent to Igdrasil developers. Thank you for helping us improve the engine!");
        Logger.Info("----- Exception Report Preview -----");
        Logger.Info(str.ToString());
        Logger.Info("------- Exception Report End -------");
        Logger.Fatal("Uncaught exception: {0}", exception);
        Console.ResetColor();
    }
    /// <summary>
    /// Завершает работу движка
    /// </summary>
    public static void Exit()
    {
        Logger.Info("Exiting...");
        Window?.Close();
    }


    // TODO: Support loading pipeline for assets from asset manager
    /// <summary>
    /// Загружает шейдер в движок
    /// </summary>
    /// <param name="name">Имя шейдера</param>
    /// <param name="shaders">Список скриптов шейдера</param>
    public static void LoadShader(string name, IReadOnlyList<ShaderScript> shaders) => 
        AddLoadingTask(new ShaderLoadingTask(name, shaders));
    /// <summary>
    /// Загружает определение шейдера в движок и регистрирует его метаданные.
    /// </summary>
    /// <param name="definition">Определение шейдера</param>
    public static void LoadShader(IShaderDefinitionSource definition)
    {
        if (string.IsNullOrWhiteSpace(definition.Name))
            throw new ArgumentException("Shader definition must have a name.", nameof(definition));

        ShaderDefinitionRegistry.Register(definition);
        LoadShader(definition.Name, definition.Scripts);
    }
    /// <summary>
    /// Выгружает шейдер из движка
    /// </summary>
    /// <param name="name">Имя шейдера</param>
    /// <param name="shader">Скомпилированная программа шейдера</param>
    public static void LoadShader(string name, CompiledShaderProgram shader) => 
        AddLoadingTask(new RawShaderLoadingTask(name, shader));
    /// <summary>
    /// Выгружает шейдер из движка
    /// </summary>
    /// <param name="name">Имя шейдера</param>
    public static void UnloadShader(string name)
    {
        var loadingTask = GraphicsLoadersWritable.FirstOrDefault(loader =>
            (loader is ShaderLoadingTask shaderLoadingTask && shaderLoadingTask.Name == name)
            || (loader is RawShaderLoadingTask rawShaderLoadingTask && rawShaderLoadingTask.Name == name)
        );
        if (loadingTask == null)
            Logger.Warning("Shader {0} not found!", name);
        else RemoveLoadingTask(loadingTask);
    }
    /// <summary>
    /// Загружает текстуру в движок
    /// </summary>
    /// <param name="name">Имя текстуры</param>
    /// <param name="image">Данные изображения</param>
    public static void LoadTexture(string name, RawImage image) => 
        AddLoadingTask(new TextureLoadingTask(name, image));
    /// <summary>
    /// Выгружает текстуру из движка
    /// </summary>
    /// <param name="name">Имя текстуры</param>
    public static void UnloadTexture(string name)
    {
        var loadingTask = GraphicsLoadersWritable.FirstOrDefault(loader =>
            loader is TextureLoadingTask textureLoadingTask && textureLoadingTask.Name == name
        );
        if (loadingTask == null)
            Logger.Warning("Texture {0} not found!", name);
        else RemoveLoadingTask(loadingTask);
    }
    /// <summary>
    /// Добавляет задачу загрузки графического ресурса
    /// </summary>
    /// <param name="task">Задача загрузки графического ресурса</param>
    public static void AddLoadingTask(GraphicsLoadingTask task)
    {
        Logger.Debug("Loading task {0} added!", task);
        GraphicsLoadersWritable.Add(task);
        if (Context != null) task.Load();
    }
    /// <summary>
    /// Удаляет задачу загрузки графического ресурса
    /// </summary>
    /// <param name="task">Задача загрузки графического ресурса</param>
    public static void RemoveLoadingTask(GraphicsLoadingTask task)
    {
        if (Context != null) task.Unload();
        GraphicsLoadersWritable.Remove(task);
        Logger.Info("Loading task {0} removed!", task);
    }
    /// <summary>
    /// Событие обновления движка
    /// </summary>
    public static event Action<float>? OnUpdate; 
    /// <summary>
    /// Событие после обновления движка
    /// </summary>
    public static event Action? OnAfterUpdate; 
    /// <summary>
    /// Событие при закрытии движка
    /// </summary>
    public static event Action? OnClose; 
    /// <summary>
    /// Событие при загрузке движка
    /// </summary>
    public static event Action? OnLoad; 
    /// <summary>
    /// Событие при возникновении исключения в движке
    /// </summary>
    public static event Action<StringBuilder>? OnException; 
}
