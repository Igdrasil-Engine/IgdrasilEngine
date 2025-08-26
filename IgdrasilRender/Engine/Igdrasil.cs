using System.Net.Http.Headers;
using System.Text;
using System.Web;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Loaders;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.Runtime.Task;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.ResourceTree;
using IgdrasilLogging.Engine.Logging;
using WindowOptions = IgdrasilEngine.Engine.Graphics.WindowOptions;

namespace IgdrasilEngine.Engine;

public static class Igdrasil
{
    public static ResourceTree<object> Resources { get; } = new();
    public static GameWindow? Window { get; private set; }
    public static IRenderContext? Context => Window?.Context;
    
    internal static List<GraphicsLoadingTask> GraphicsLoadersWritable { get; } = [];
    public static IReadOnlyList<GraphicsLoadingTask> GraphicsLoaders => GraphicsLoadersWritable;

    private static readonly StringBuilder LogBuffer = new();
    private static readonly LoggingContext LoggingContext = new(
        Console.Out,
        new StringWriter(LogBuffer)
    );
    internal static readonly ILogger Logger = GetLogger("Igdrasil Engine");

    public static LoggingLevel Level
    {
        get => LoggingContext.Level;
        set => LoggingContext.Level = value;
    }
    static Igdrasil()
    {
        Thread.CurrentThread.Name = "Engine Init Worker";
        Directory.CreateDirectory("logs");
        LoggingContext.AddWriter(new StreamWriter(new FileStream(
            $"logs/{DateTime.Now:dd-MM-yyyy HHmmss}.log", 
            FileMode.CreateNew, FileAccess.Write
        )));
        ResourceHelper.Logger = Logger;
        AbstractGameEvent.Logger = Logger;
    }
    
    public static ILogger GetLogger(string tag) => LoggerFactory.CreateLogger(tag, LoggingContext);

    public static void InitializeWindow(WindowOptions options)
    {
        Window = new GameWindow(options);
        InitializeWithoutWindow();
        Logger.Info("Window initialized!");
    }

    public static void InitializeWithoutWindow()
    {
        TaskManager.Initialize();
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
            Resources.Clear();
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
        str.Append("## Render Engine: ").AppendLine(Window?.Engine.ToString());
        
        str.AppendLine("## Loaders: ");
        foreach (var loader in GraphicsLoadersWritable)
            str.Append("* ").Append(loader.GetType().FullName ?? loader.GetType().Name)
                .Append(" - ").AppendLine(loader.Loaded ? "Loaded" : "Not Loaded");
        OnException?.Invoke(str);
        // str.Append("## Scene: ").AppendLine(SceneManager.CurrentName);

        List<string> tags = ["Bug", "Auto Reported"];
        if (exception is IgdrasilException e)
        {
            e.WriteAdditionalData(str);
            tags.AddRange(e.AdditionalTags);
        }
        str.AppendLine("# Log:").AppendLine(LogBuffer.ToString());
        
        // TODO: [CRITICAL] REPLACE WITH BETTER SOLUTION!!!
        HttpClient client = new();
        client.DefaultRequestHeaders.Accept.ParseAdd("*/*");
        client.DefaultRequestHeaders.UserAgent.ParseAdd("Igdrasil Engine/1.0.0");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            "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"
        );
        client.DefaultRequestHeaders.Add("X-GitHub-Api-Version", "2022-11-28");
        var post = client.PostAsync(
            "https://api.github.com/repos/Igdrasil-Engine/IgdrasilEngine/issues",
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


    public static void LoadShader(string name, IReadOnlyList<ShaderScript> shaders)
    {
        AddLoadingTask(new ShaderLoadingTask(name, shaders));
        Logger.Info("Loading task of shader with name {0} added!", name);
    }
    public static void LoadShader(string name, CompiledShaderProgram shader)
    {
        AddLoadingTask(new RawShaderLoadingTask(name, shader));
        Logger.Info("Loading task of shader with name {0} added!", name);
    }

    public static void LoadTexture(string name, RawImage image)
    {
        AddLoadingTask(new TextureLoadingTask(name, image));
        Logger.Info("Loading task of texture with name {0} added!", name);
    }

    public static void AddLoadingTask(GraphicsLoadingTask task)
    {
        GraphicsLoadersWritable.Add(task);
        if (Context != null)
            task.Load();
    }
    public static void RemoveLoadingTask(GraphicsLoadingTask task)
    {
        GraphicsLoadersWritable.Remove(task);
    }
    
    public static event Action<float>? OnUpdate; 
    public static event Action? OnAfterUpdate; 
    public static event Action? OnClose; 
    public static event Action<StringBuilder>? OnException; 
}