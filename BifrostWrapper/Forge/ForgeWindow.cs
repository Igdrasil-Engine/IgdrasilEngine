using IgdrasilEngine.Engine.Bifrost.Forge.Interop;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>A native Forge window. Pump events with Update and dispose on the rendering thread.</summary>
public sealed class ForgeWindow : ForgeObject
{
    internal ForgeWindow(ulong handle, ForgeContext context) : base(handle, context) { }

    /// <summary>Pumps native events and returns false after the window closes.</summary>
    public bool Update()
    {
        CheckUsable(); ForgeNative.Check(ForgeNative.UpdateWindow(Handle, out var open)); return open != 0;
    }

    /// <summary>Acquires a frame, or returns null when suspended/not ready. Dispose unpresented frames to cancel them.</summary>
    public ForgeFrame? BeginFrame()
    {
        CheckUsable(); ForgeNative.Check(ForgeNative.BeginFrame(Handle, out var handle));
        return handle == 0 ? null : new ForgeFrame(handle, Context!);
    }

    /// <summary>Requests a new client size; Forge recreates presentation and depth resources as needed.</summary>
    public void SetSize(uint width, uint height) { CheckUsable(); ForgeNative.Check(ForgeNative.ResizeWindow(Handle, width, height)); }
    /// <summary>Minimizes or restores the window.</summary>
    public void SetMinimized(bool minimized) { CheckUsable(); ForgeNative.Check(ForgeNative.MinimizeWindow(Handle, minimized ? 1 : 0)); }
    /// <summary>Closes the window, cancels any active frame and drains GPU use.</summary>
    public void Close() { CheckUsable(); ForgeNative.Check(ForgeNative.CloseWindow(Handle)); }
}
