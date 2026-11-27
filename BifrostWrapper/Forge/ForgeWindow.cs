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

    /// <summary>Drains GLFW events accumulated since the preceding call, preserving callback order.</summary>
    public unsafe IReadOnlyList<ForgeInputEvent> DrainInput()
    {
        CheckUsable();
        var native = new ForgeNativeInputEvent[256];
        fixed (ForgeNativeInputEvent* events = native)
        {
            ForgeNative.Check(ForgeNative.DrainWindowInput(Handle, events, (uint)native.Length, out var count));
            var result = new ForgeInputEvent[count];
            for (var i = 0; i < count; i++) result[i] = new ForgeInputEvent((ForgeInputEventType)native[i].Type, native[i].Code, native[i].Action, native[i].X, native[i].Y);
            return result;
        }
    }

    /// <summary>Whether this window currently owns unlimited cursor motion.</summary>
    public bool IsCursorCaptured
    {
        get { CheckUsable(); ForgeNative.Check(ForgeNative.GetCursorCaptured(Handle, out var captured)); return captured != 0; }
    }

    /// <summary>Captures unlimited cursor motion, or restores the previous cursor mode and position. Focus loss releases capture automatically.</summary>
    /// <param name="captured">Whether to capture the cursor while this window has focus.</param>
    public void SetCursorCaptured(bool captured) { CheckUsable(); ForgeNative.Check(ForgeNative.SetCursorCaptured(Handle, captured ? 1 : 0)); }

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
