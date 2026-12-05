using IgdrasilEngine.Engine.Bifrost.Forge.Interop;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Optional bridge to Bifrost's single process-wide logging callback. Configure before rendering and clear after disposing contexts.</summary>
public static class ForgeLogging
{
    private static readonly ForgeLogCallback NativeCallback = Receive;
    private static Action<ForgeLogMessage>? _callback;

    /// <summary>Replaces the process-wide native callback. Exceptions from the managed handler are contained.</summary>
    public static void SetCallback(Action<ForgeLogMessage>? callback)
    {
        if (callback is null)
        {
            ForgeLogNative.ClearCallback();
            Volatile.Write(ref _callback, null);
        }
        else
        {
            Volatile.Write(ref _callback, callback);
            ForgeLogNative.SetCallback(NativeCallback, 0);
        }
    }

    private static void Receive(in ForgeNativeLogMessage message, nint userData)
    {
        try
        {
            Volatile.Read(ref _callback)?.Invoke(new ForgeLogMessage(message.Level, message.Category.Copy(),
                message.Message.Copy(), message.File.Copy(), message.Line));
        }
        catch { /* Never unwind a managed exception into the native renderer. */ }
    }
}
