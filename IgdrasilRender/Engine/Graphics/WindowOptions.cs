using System.Reflection;
using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.Core.Contexts;
using Silk.NET.Maths;
using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine.Graphics;

public class WindowOptions
{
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
    
    public WindowOptions()
    {
        IsVisible = true;
        Position = new IVector2(50, 50);
        Size = new IVector2(1280, 720);
        FramesPerSecond = 0.0;
        UpdatesPerSecond = 0.0;
        Engine = "OpenGL";
        
        var title = "Igdrasil Engine Window";
        try
        {
            var name = Assembly.GetEntryAssembly()?.GetName().Name;
            if (name != null)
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

    static WindowOptions()
    {
        var title = "Silk.NET Window";
        try
        {
            var name = Assembly.GetEntryAssembly()?.GetName().Name;
            if (name != null)
                title = name;
        }
        catch
        {
        }
        Default = new WindowOptions(true, new IVector2(50, 50), new IVector2(1280, 720), 0.0, 0.0,
            "OpenGL", title, WindowState.Normal, WindowBorder.Resizable, true, false, VideoMode.Default);
        DefaultVulkan = new WindowOptions(true, new IVector2(50, 50), new IVector2(1280, 720), 0.0, 0.0,
            "Vulkan", title, WindowState.Normal, WindowBorder.Resizable, false, false, VideoMode.Default);
    }

    public static WindowOptions Default { get; }
    public static WindowOptions DefaultVulkan { get; }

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


    public bool IsVisible { get; set; }

    public bool IsEventDriven { get; set; }

    public bool IsContextControlDisabled { get; set; }

    public VideoMode VideoMode { get; set; }

    public int? PreferredDepthBufferBits { get; set; }

    public int? PreferredStencilBufferBits { get; set; }

    public IVector4? PreferredBitDepth { get; set; }

    public int? Samples { get; set; }

    public IVector2 Position { get; set; }

    public IVector2 Size { get; set; }

    public double FramesPerSecond { get; set; }

    public double UpdatesPerSecond { get; set; }

    public bool VSync { get; set; }

    public string Title { get; set; }

    public WindowState WindowState { get; set; }

    public WindowBorder WindowBorder { get; set; }

    public bool TransparentFramebuffer { get; set; }

    public bool TopMost { get; set; }

    public IGLContext? SharedContext { get; set; }

    public string? WindowClass { get; set; }
    public string Engine { get; set; }
}