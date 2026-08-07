using System.Reflection;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using Silk.NET.Core.Contexts;
using Silk.NET.Maths;
using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine.Graphics;

/// <summary>
/// Опции создания окна графического контекста
/// </summary>
public class WindowOptions
{
    /// <summary>
    /// Создает опции окна графического контекста
    /// </summary>
    /// <param name="isVisible">Определяет, будет ли окно видимым после создания</param>
    /// <param name="position">Позиция окна на экране</param>
    /// <param name="size">Размер окна</param>
    /// <param name="framesPerSecond">Частота кадров в секунду</param>
    /// <param name="updatesPerSecond">Частота обновлений в секунду</param>
    /// <param name="engine">Движок графики</param>
    /// <param name="title">Заголовок окна</param>
    /// <param name="windowState">Состояние окна</param>
    /// <param name="windowBorder">Граница окна</param>
    /// <param name="isVSync">Включен ли вертикальный синхроимпульс</param>
    /// <param name="shouldSwapAutomatically">Определяет, будет ли автоматический обмен буферов</param>
    /// <param name="videoMode">Режим видео</param>
    /// <param name="preferredDepthBufferBits">Предпочтительное количество бит глубины буфера</param>
    /// <param name="preferredStencilBufferBits">Предпочтительное количество бит буфера трафарета</param>
    /// <param name="preferredBitDepth">Предпочтительная глубина цвета</param>
    /// <param name="transparentFramebuffer">Определяет, будет ли прозрачный фреймбуфер</param>
    /// <param name="topMost">Определяет, будет ли окно всегда поверх других окон</param>
    /// <param name="isEventDriven">Определяет, будет ли окно работать в событийном режиме</param>
    /// <param name="sharedContext">Общий контекст OpenGL</param>
    /// <param name="samples">Количество сэмплов для мультисемплинга</param>
    /// <param name="windowClass">Класс окна</param>
    /// <param name="isContextControlDisabled">Определяет, будет ли отключено управление контекстом</param>
    public WindowOptions(
        bool isVisible,
        IVector2 position,
        IVector2 size,
        double framesPerSecond,
        double updatesPerSecond,
        string engine,
        string title,
        WindowState windowState,
        WindowBorder windowBorder,
        bool isVSync,
        bool shouldSwapAutomatically,
        VideoMode videoMode, int? preferredDepthBufferBits = null,
        int? preferredStencilBufferBits = null,
        IVector4? preferredBitDepth = null,
        bool transparentFramebuffer = false,
        bool topMost = false,
        bool isEventDriven = false,
        IGLContext? sharedContext = null,
        int? samples = null,
        string? windowClass = null,
        bool isContextControlDisabled = false)
    {
        IsVisible = isVisible;
        Position = position;
        Size = size;
        FramesPerSecond = framesPerSecond;
        UpdatesPerSecond = updatesPerSecond;
        Engine = engine;
        Title = title;
        WindowState = windowState;
        WindowBorder = windowBorder;
        VideoMode = videoMode;
        TransparentFramebuffer = transparentFramebuffer;
        TopMost = topMost;
        IsEventDriven = isEventDriven;
        VSync = isVSync;
        SharedContext = sharedContext;
        PreferredDepthBufferBits = preferredDepthBufferBits;
        PreferredStencilBufferBits = preferredStencilBufferBits;
        PreferredBitDepth = preferredBitDepth;
        Samples = samples;
        WindowClass = windowClass;
        IsContextControlDisabled = isContextControlDisabled;
    }
    /// <summary>
    /// Создает опции окна графического контекста с настройками по умолчанию
    /// </summary>
    public WindowOptions()
    {
        IsVisible = true;
        Position = new IVector2(50, 50);
        Size = new IVector2(
            GetConfiguredWindowDimension("Igdrasil.WindowWidth", 1280),
            GetConfiguredWindowDimension("Igdrasil.WindowHeight", 720));
        FramesPerSecond = 0.0;
        UpdatesPerSecond = 0.0;
        Engine = "OpenGL";
        
        var title = GetConfiguredWindowTitle() ?? "Igdrasil Engine Window";
        try
        {
            var name = Assembly.GetEntryAssembly()?.GetName().Name;
            if (name != null && string.IsNullOrWhiteSpace(GetConfiguredWindowTitle()))
                title = name;
        }
        catch
        {
        }
        Title = title;
        WindowState = WindowState.Normal;
        WindowBorder = WindowBorder.Resizable;
        VideoMode = VideoMode.Default;
        TransparentFramebuffer = false;
        TopMost = false;
        IsEventDriven = false;
        VSync = true;
        SharedContext = null;
        PreferredDepthBufferBits = null;
        PreferredStencilBufferBits = null;
        PreferredBitDepth = null;
        Samples = null;
        WindowClass = null;
        IsContextControlDisabled = false;
    }
    /// <summary>
    /// Статические опции окна графического контекста по умолчанию
    /// </summary>
    static WindowOptions()
    {
        var title = GetConfiguredWindowTitle() ?? "Silk.NET Window";
        try
        {
            var name = Assembly.GetEntryAssembly()?.GetName().Name;
            if (name != null && string.IsNullOrWhiteSpace(GetConfiguredWindowTitle()))
                title = name;
        }
        catch
        {
        }
        var size = new IVector2(
            GetConfiguredWindowDimension("Igdrasil.WindowWidth", 1280),
            GetConfiguredWindowDimension("Igdrasil.WindowHeight", 720));
        Default = new WindowOptions(true, new IVector2(50, 50), size, 0.0, 0.0,
            "OpenGL", title, WindowState.Normal, WindowBorder.Resizable, true, false, VideoMode.Default);
        DefaultVulkan = new WindowOptions(true, new IVector2(50, 50), size, 0.0, 0.0,
            "Vulkan", title, WindowState.Normal, WindowBorder.Resizable, false, false, VideoMode.Default);
    }

    private static string? GetConfiguredWindowTitle() =>
        AppContext.GetData("Igdrasil.WindowTitle") as string;

    private static int GetConfiguredWindowDimension(string key, int fallback)
    {
        return AppContext.GetData(key) is int value && value > 0
            ? value
            : fallback;
    }
    /// <summary>
    /// Статические опции окна графического контекста по умолчанию
    /// </summary>
    public static WindowOptions Default { get; }
    /// <summary>
    /// Статические опции окна графического контекста по умолчанию для Vulkan
    /// </summary>
    public static WindowOptions DefaultVulkan { get; }

    /// <summary>
    /// Преобразует в опции Silk.NET.Windowing
    /// </summary>
    internal Silk.NET.Windowing.WindowOptions SilkOptions => new(
        IsVisible, 
        new Vector2D<int>(Position.X, Position.Y),
        new Vector2D<int>(Size.X, Size.Y),
        FramesPerSecond,
        UpdatesPerSecond,
        GraphicsAPI.None, 
        Title,
        WindowState,
        WindowBorder,
        VSync,
        false,
        VideoMode,
        PreferredDepthBufferBits,
        PreferredStencilBufferBits,
        PreferredBitDepth.HasValue ? new Vector4D<int>(
            PreferredBitDepth.Value.X,
            PreferredBitDepth.Value.Y, 
            PreferredBitDepth.Value.Z,
            PreferredBitDepth.Value.W) : null,
        TransparentFramebuffer,
        TopMost,
        IsEventDriven,
        SharedContext,
        Samples,
        WindowClass,
        IsContextControlDisabled);

    /// <summary>
    /// Определяет, будет ли окно видимым после создания
    /// </summary>
    public bool IsVisible { get; set; }

    /// <summary>
    /// Определяет, будет ли окно работать в событийном режиме
    /// </summary>
    public bool IsEventDriven { get; set; }

    /// <summary>
    /// Определяет, будет ли отключено управление контекстом
    /// </summary>
    public bool IsContextControlDisabled { get; set; }
    
    /// <summary>
    /// Режим видео
    /// </summary>
    public VideoMode VideoMode { get; set; }

    /// <summary>
    /// Предпочтительное количество бит глубины буфера
    /// </summary>
    public int? PreferredDepthBufferBits { get; set; }

    /// <summary>
    /// Предпочтительное количество бит буфера трафарета
    /// </summary>
    public int? PreferredStencilBufferBits { get; set; }

    /// <summary>
    /// Предпочтительная глубина цвета
    /// </summary>
    public IVector4? PreferredBitDepth { get; set; }

    /// <summary>
    /// Количество сэмплов для мультисемплинга
    /// </summary>
    public int? Samples { get; set; }

    /// <summary>
    /// Позиция окна на экране
    /// </summary>
    public IVector2 Position { get; set; }

    /// <summary>
    /// Размер окна
    /// </summary>
    public IVector2 Size { get; set; }

    /// <summary>
    /// Частота кадров в секунду
    /// </summary>
    public double FramesPerSecond { get; set; }

    /// <summary>
    /// Частота обновлений в секунду
    /// </summary>
    public double UpdatesPerSecond { get; set; }

    /// <summary>
    /// Включен ли вертикальный синхроимпульс
    /// </summary>
    public bool VSync { get; set; }

    /// <summary>
    /// Заголовок окна
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// Состояние окна
    /// </summary>
    public WindowState WindowState { get; set; }

    /// <summary>
    /// Граница окна
    /// </summary>
    public WindowBorder WindowBorder { get; set; }

    /// <summary>
    /// Определяет, будет ли прозрачный фреймбуфер
    /// </summary>
    public bool TransparentFramebuffer { get; set; }

    /// <summary>
    /// Определяет, будет ли окно всегда поверх других окон
    /// </summary>
    public bool TopMost { get; set; }

    /// <summary>
    /// Общий контекст OpenGL
    /// </summary>
    public IGLContext? SharedContext { get; set; }

    /// <summary>
    /// Класс окна
    /// </summary>
    public string? WindowClass { get; set; }

    /// <summary>
    /// Движок графики
    /// </summary>
    public string Engine { get; set; }
}
