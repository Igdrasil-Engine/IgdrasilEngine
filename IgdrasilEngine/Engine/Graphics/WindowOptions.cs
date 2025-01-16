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
        Vector2I position,
        Vector2I size,
        double framesPerSecond,
        double updatesPerSecond,
        RenderEngine engine,
        string title,
        WindowState windowState,
        WindowBorder windowBorder,
        bool isVSync,
        bool shouldSwapAutomatically,
        VideoMode videoMode, int? preferredDepthBufferBits = null,
        int? preferredStencilBufferBits = null,
        Vector4I? preferredBitDepth = null,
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
        ShouldSwapAutomatically = shouldSwapAutomatically;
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
        Position = new Vector2I(50, 50);
        Size = new Vector2I(1280, 720);
        FramesPerSecond = 0.0;
        UpdatesPerSecond = 0.0;
        Engine = RenderEngine.OpenGL;
        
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
        Title = title;
        WindowState = WindowState.Normal;
        WindowBorder = WindowBorder.Resizable;
        ShouldSwapAutomatically = false;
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
        Default = new WindowOptions(true, new Vector2I(50, 50), new Vector2I(1280, 720), 0.0, 0.0,
            RenderEngine.OpenGL, title, WindowState.Normal, WindowBorder.Resizable, true, false, VideoMode.Default);
        DefaultVulkan = new WindowOptions(true, new Vector2I(50, 50), new Vector2I(1280, 720), 0.0, 0.0,
            RenderEngine.Vulkan, title, WindowState.Normal, WindowBorder.Resizable, false, false, VideoMode.Default);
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
        ShouldSwapAutomatically,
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

    public bool ShouldSwapAutomatically { get; set; }

    public bool IsEventDriven { get; set; }

    public bool IsContextControlDisabled { get; set; }

    public VideoMode VideoMode { get; set; }

    public int? PreferredDepthBufferBits { get; set; }

    public int? PreferredStencilBufferBits { get; set; }

    public Vector4I? PreferredBitDepth { get; set; }

    public int? Samples { get; set; }

    public Vector2I Position { get; set; }

    public Vector2I Size { get; set; }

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
    public RenderEngine Engine { get; set; }
}