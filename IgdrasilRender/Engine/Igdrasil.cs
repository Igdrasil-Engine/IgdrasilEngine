using System.IO.Compression;
using System.Text;
using System.Web;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Loaders;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.Runtime.ResourceManagement;
using IgdrasilEngine.Engine.Runtime.Task;
using IgdrasilEngine.Engine.Utils;
using IgdrasilLogging.Engine.Logging;
using WindowOptions = IgdrasilEngine.Engine.Graphics.WindowOptions;

namespace IgdrasilEngine.Engine;

public static class Igdrasil
{
    public static IAssetManager AssetManager { get; private set; } = new StaticAssetManager();
    public static GameWindow? Window { get; private set; }
    public static IRenderContext? Context => Window?.Context;
    
    internal static readonly List<GraphicsLoadingTask> GraphicsLoadersWritable = [];
    public static IReadOnlyList<GraphicsLoadingTask> GraphicsLoaders => GraphicsLoadersWritable;

    private static readonly StringBuilder LogBuffer = new();
    private static readonly LoggingContext LoggingContext = new(
        Console.Out,
        new StringWriter(LogBuffer)
    );
    internal static readonly ILogger Logger = GetLogger("Igdrasil Engine");

    public static LoggingLevel LogLevel
    {
        get => LoggingContext.Level;
        set => LoggingContext.Level = value;
    }
    static Igdrasil()
    {
        Thread.CurrentThread.Name = "Engine Init Worker";
        ResourceHelper.Logger = Logger;
        AbstractGameEvent.Logger = Logger;
    }
    
    public static void ModifyLoggerContext(params TextWriter[] writers)
    {
        foreach (var textWriter in writers)
            LoggingContext.AddWriter(textWriter);
    }
    
    public static ILogger GetLogger(string tag) => LoggerFactory.CreateLogger(tag, LoggingContext);

    private static readonly string[] MultiThreadedEngines = ["Vulkan", "Direct3D12"];
    public static void InitializeWindow(WindowOptions options, int renderThreads = 4, bool onlyLatestLog = true)
    {
        InitializeLogger(onlyLatestLog);
        TaskManager.Initialize(MultiThreadedEngines.Contains(options.Engine), renderThreads);
        Window = new GameWindow(options);
        Logger.Info("Window initialized!");
    }

    public static void InitializeWithoutWindow(bool onlyLatestLog = true)
    {
        InitializeLogger(onlyLatestLog);
        TaskManager.Initialize();
    }

    private static void InitializeLogger(bool onlyLatest = true)
    {
        Directory.CreateDirectory("logs");
        if (onlyLatest)
        {
            // Create or overwrite latest log file
            LoggingContext.AddWriter(new StreamWriter(new FileStream(
                "logs/latest.log", 
                FileMode.CreateNew, FileAccess.Write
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

    public static void ChangeAssetManager(IAssetManager assetManager)
    {
        AssetManager = assetManager;
        Logger.Info("Asset manager changed to {0}!", assetManager.GetType().Name);
    }

    public static void Start(bool hideConsole = true, bool sendExceptions = true)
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

    private static void LogExceptionsAndExit(Exception exception)
    {
        Logger.Error(exception.ToString());
        Environment.Exit(-1);
    }

    private static void ReportExceptions(Exception exception)
    {
        if (exception.TargetSite?.ReflectedType?.Namespace?.StartsWith("Igdrasil") is not true) return;

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Uncaught exception: {exception.Message}");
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
            "https://engine.igdrasil-project.ru/issues/send",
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
        Console.WriteLine(
            $"Uncaught exception sent status: {post is { IsCompletedSuccessfully: true, Result.IsSuccessStatusCode: true }}");
        Console.WriteLine($"Response: {post.Result.ReasonPhrase}");
        Console.ResetColor();
    }

    public static void Exit()
    {
        Logger.Info("Exiting...");
        Window?.Close();
    }


    // TODO: Support loading pipeline for assets from asset manager
    public static void LoadShader(string name, IReadOnlyList<ShaderScript> shaders) => 
        AddLoadingTask(new ShaderLoadingTask(name, shaders));
    public static void LoadShader(string name, CompiledShaderProgram shader) => 
        AddLoadingTask(new RawShaderLoadingTask(name, shader));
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
    
    public static void LoadTexture(string name, RawImage image) => 
        AddLoadingTask(new TextureLoadingTask(name, image));

    public static void UnloadTexture(string name)
    {
        var loadingTask = GraphicsLoadersWritable.FirstOrDefault(loader =>
            loader is TextureLoadingTask textureLoadingTask && textureLoadingTask.Name == name
        );
        if (loadingTask == null)
            Logger.Warning("Texture {0} not found!", name);
        else RemoveLoadingTask(loadingTask);
    }

    public static void AddLoadingTask(GraphicsLoadingTask task)
    {
        Logger.Info("Loading task {0} added!", task);
        GraphicsLoadersWritable.Add(task);
        if (Context != null) task.Load();
    }
    public static void RemoveLoadingTask(GraphicsLoadingTask task)
    {
        if (Context != null) task.Unload();
        GraphicsLoadersWritable.Remove(task);
        Logger.Info("Loading task {0} removed!", task);
    }
    
    public static event Action<float>? OnUpdate; 
    public static event Action? OnAfterUpdate; 
    public static event Action? OnClose; 
    public static event Action? OnLoad; 
    public static event Action<StringBuilder>? OnException; 
}