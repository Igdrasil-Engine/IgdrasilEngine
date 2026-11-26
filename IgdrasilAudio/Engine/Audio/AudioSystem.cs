using FFMpegCore;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Utils;
using IgdrasilLogging.Engine.Logging;
using Silk.NET.OpenAL;

namespace IgdrasilEngine.Engine.Audio;

internal static unsafe class AudioSystem
{
    internal static ILogger Logger => ResourceHelper.Logger ?? LoggerFactory.NullLogger;
    private static readonly AL Al;
    private static readonly ALContext Context;
    private static Device* _device;
    
    private static readonly Dictionary<string, IntPtr> Contexts = new();
    private static readonly List<uint> Buffers = [];
    private static readonly List<uint> Sources = [];
    private static Context* _currentContext;
    
    static AudioSystem()
    {
        Al = AL.GetApi();
        Context = ALContext.GetApi();
        GlobalFFOptions.Configure(new FFOptions
        {
            BinaryFolder = $"{Directory.GetCurrentDirectory()}/libs",
            WorkingDirectory = Directory.GetCurrentDirectory()
        });
    }

    // Device management
    public static void OpenDevice(string? deviceName)
    {
        _device = Context.OpenDevice(deviceName);
    }
    public static void CloseDevice()
    {
        Context.CloseDevice(_device);
        _device = null;
    }

    // Context management
    public static void CreateContext(string name)
    {
        if (_device == null) return;
        Contexts[name] = new IntPtr(Context.CreateContext(_device, null));
    }
    public static void SelectContext(string name)
    {
        _currentContext = (Context*)Contexts[name];
        Context.MakeContextCurrent(_currentContext);
    }
    public static void DestroyContext()
    {
        if (_currentContext == null) return;
        Context.DestroyContext(_currentContext);
        _currentContext = null;
    }
    public static void DestroyContext(string name)
    {
        var context = (Context*)Contexts[name];
        if (_currentContext == context) 
            _currentContext = null;
        Context.DestroyContext(context);
    }
    
    // Buffer management
    public static uint CreateBuffer()
    {
        var id = Al.GenBuffer();
        Buffers.Add(id);
        return id;
    }
    public static void DestroyBuffer(uint bufferId)
    {
        Buffers.Remove(bufferId);
        Al.DeleteBuffer(bufferId);
    }
    public static void BufferData<T>(uint bufferId, BufferFormat format, T[] data, int frequency) where T : unmanaged
    {
        Al.BufferData(bufferId, format, data, frequency);
    }
    
    // Source management
    public static uint CreateSource()
    {
        var id = Al.GenSource();
        Sources.Add(id);
        return id;
    }
    public static void DestroySource(uint sourceId)
    {
        Sources.Remove(sourceId);
        Al.DeleteSource(sourceId);
    }
    public static void SetSourceProperty(uint sourceId, SourceBoolean property, bool value)
    {
        Al.SetSourceProperty(sourceId, property, value);
    }
    public static void SetSourceProperty(uint sourceId, SourceInteger property, int value)
    {
        Al.SetSourceProperty(sourceId, property, value);
    }
    public static void SetSourceProperty(uint sourceId, SourceInteger property, int[] value)
    {
        fixed (int* ptr = value)
            Al.SetSourceProperty(sourceId, property, ptr);
    }
    public static void SetSourceProperty(uint sourceId, SourceInteger property, uint value)
    {
        Al.SetSourceProperty(sourceId, property, value);
    }
    public static void SetSourceProperty(uint sourceId, SourceInteger property, uint[] value)
    {
        fixed (uint* ptr = value)
            Al.SetSourceProperty(sourceId, property, ptr);
    }
    public static void SetSourceProperty(uint sourceId, SourceFloat property, float value)
    {
        Al.SetSourceProperty(sourceId, property, value);
    }
    public static void SetSourceProperty(uint sourceId, SourceVector3 property, FVector3 value)
    {
        Al.SetSourceProperty(sourceId, property, value.X, value.Y, value.Z);
    }
    public static void SourceQueueBuffers(uint sourceId, uint[] bufferIds)
    {
        Al.SourceQueueBuffers(sourceId, bufferIds);
    }
    public static void SourceUnqueueBuffers(uint sourceId, uint[] bufferIds)
    {
        Al.SourceUnqueueBuffers(sourceId, bufferIds);
    }
    public static void Play(uint sourceId)
    {
        Al.SourcePlay(sourceId);
    }
    public static void Pause(uint sourceId)
    {
        Al.SourcePause(sourceId);
    }
    public static void Stop(uint sourceId)
    {
        Al.SourceStop(sourceId);
    }
    public static void Rewind(uint sourceId)
    {
        Al.SourceRewind(sourceId);
    }
    
    // Listener management
    public static void SetListenerProperty(ListenerFloat property, float value)
    {
        Al.SetListenerProperty(property, value);
    }
    public static void SetListenerProperty(ListenerFloatArray property, float[] value)
    {
        fixed (float* ptr = value)
            Al.SetListenerProperty(property, ptr);
    }
    public static void SetListenerProperty(ListenerVector3 property, FVector3 value)
    {
        Al.SetListenerProperty(property, value.X, value.Y, value.Z);
    }
    

    public static void Dispose()
    {
        foreach (var (_, context) in Contexts)
            Context.DestroyContext((Context*)context);
        Contexts.Clear();
        
        foreach (var id in Buffers)
            Al.DeleteBuffer(id);
        Buffers.Clear();
        
        foreach (var id in Sources)
            Al.DeleteSource(id);
        Sources.Clear();
        
        Context.Dispose();
        Al.Dispose();
    }
}
