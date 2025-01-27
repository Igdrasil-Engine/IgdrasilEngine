using System.Management;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Web;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Loaders;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Input;
using IgdrasilEngine.Engine.Runtime.Task;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Utils.ResourceTree;
using Silk.NET.Windowing;
using WindowOptions = IgdrasilEngine.Engine.Graphics.WindowOptions;

namespace IgdrasilEngine.Engine;

public static class Igdrasil
{
    public static ResourceTree<object> Resources { get; } = new();
    public static GameWindow? Window { get; private set; }
    public static IRenderContext? Context => Window?.Context;
    
    internal static List<GraphicsLoadingTask> GraphicsLoadersWritable { get; } = [];
    public static IReadOnlyList<GraphicsLoadingTask> GraphicsLoaders => GraphicsLoadersWritable;

    public static void Initialize(WindowOptions options, int threads)
    {
        Window = new GameWindow(options);
        InitializeWithoutWindow(threads);
    }

    public static void InitializeWithoutWindow(int threads)
    {
        TaskManager.Initialize(threads);
        TaskManager.Start();
    }

    public static void Start(string startScene, bool hideConsole = true, bool sendExceptions = true)
    {
        if (hideConsole) CLI.Hide();

        if (sendExceptions)
        {
            AppDomain.CurrentDomain.UnhandledException += (_, args) => HandleException((Exception) args.ExceptionObject);
            TaskScheduler.UnobservedTaskException += (_, args) => HandleException(args.Exception);
        }


        if (!SceneManager.LoadCopy(startScene) && !SceneManager.LoadCopy(0))
            throw new ApplicationException("Scene list is empty!");

        if (Window == null) return;
        Window.Update += delta =>
        {
            TaskManager.Update();
            SceneManager.Current?.Update((float)delta);
            TaskManager.Wait();
            InputSystem.UpdateSystem();
        };
        Window.Closing += () =>
        {
            TaskManager.Stop();
            SceneManager.Clear();
            Resources.Clear();
        };
        Window.Run();
    }


    private static void HandleException(Exception exception)
    {
        if (exception.TargetSite?.ReflectedType?.Namespace?.StartsWith("IgdrasilEngine") is not true) return;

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
        str.Append("## Scene: ").AppendLine(SceneManager.CurrentName);

        if (exception is IgdrasilException e) e.WriteAdditionalData(str);
        
        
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
                      "labels": [
                          "bug",
                          "autoreported"
                      ]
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
        Window?.Close();
    }


    public static void LoadShader(string name, IReadOnlyList<ShaderScript> shaders)
    {
        AddLoadingTask(new ShaderLoadingTask(name, shaders));
    }
    public static void LoadShader(string name, CompiledShaderProgram shader)
    {
        AddLoadingTask(new RawShaderLoadingTask(name, shader));
    }

    public static void LoadTexture(string name, RawImage image)
    {
        AddLoadingTask(new TextureLoadingTask(name, image));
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
}