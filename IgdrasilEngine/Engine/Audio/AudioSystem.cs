using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.OpenAL;

namespace IgdrasilEngine.Engine.Audio;

internal static unsafe class AudioSystem
{
    private static AL _al;
    private static ALContext _context;
    private static Device* _device;
    
    private static Dictionary<string, IntPtr> _contexts = new();
    private static List<uint> _buffers = new();
    private static List<uint> _sources = new();
    private static Context* _currentContext;
    
    public static void Initialize()
    {
        _al = AL.GetApi();
        _context = ALContext.GetApi();
    }

    // Device management
    public static void OpenDevice(string? deviceName)
    {
        _device = _context.OpenDevice(deviceName);
    }
    public static void CloseDevice()
    {
        _context.CloseDevice(_device);
        _device = null;
    }

    // Context management
    public static void CreateContext(string name)
    {
        if (_device == null) return;
        _contexts[name] = new IntPtr(_context.CreateContext(_device, null));
    }
    public static void SelectContext(string name)
    {
        _currentContext = (Context*)_contexts[name];
        _context.MakeContextCurrent(_currentContext);
    }
    public static void DestroyContext()
    {
        if (_currentContext == null) return;
        _context.DestroyContext(_currentContext);
        _currentContext = null;
    }
    public static void DestroyContext(string name)
    {
        var context = (Context*)_contexts[name];
        if (_currentContext == context) 
            _currentContext = null;
        _context.DestroyContext(context);
    }
    
    // Buffer management
    public static uint CreateBuffer()
    {
        var id = _al.GenBuffer();
        _buffers.Add(id);
        return id;
    }
    public static void DestroyBuffer(uint bufferId)
    {
        _buffers.Remove(bufferId);
        _al.DeleteBuffer(bufferId);
    }
    public static void BufferData<T>(uint bufferId, BufferFormat format, T[] data, int frequency) where T : unmanaged
    {
        _al.BufferData(bufferId, format, data, frequency);
    }
    
    // Source management
    public static uint CreateSource()
    {
        var id = _al.GenSource();
        _sources.Add(id);
        return id;
    }
    public static void DestroySource(uint sourceId)
    {
        _sources.Remove(sourceId);
        _al.DeleteSource(sourceId);
    }
    public static void SetSourceProperty(uint sourceId, SourceBoolean property, bool value)
    {
        _al.SetSourceProperty(sourceId, property, value);
    }
    public static void SetSourceProperty(uint sourceId, SourceInteger property, int value)
    {
        _al.SetSourceProperty(sourceId, property, value);
    }
    public static void SetSourceProperty(uint sourceId, SourceInteger property, int[] value)
    {
        fixed (int* ptr = value)
            _al.SetSourceProperty(sourceId, property, ptr);
    }
    public static void SetSourceProperty(uint sourceId, SourceInteger property, uint value)
    {
        _al.SetSourceProperty(sourceId, property, value);
    }
    public static void SetSourceProperty(uint sourceId, SourceInteger property, uint[] value)
    {
        fixed (uint* ptr = value)
            _al.SetSourceProperty(sourceId, property, ptr);
    }
    public static void SetSourceProperty(uint sourceId, SourceFloat property, float value)
    {
        _al.SetSourceProperty(sourceId, property, value);
    }
    public static void SetSourceProperty(uint sourceId, SourceVector3 property, Vector3 value)
    {
        _al.SetSourceProperty(sourceId, property, value.X, value.Y, value.Z);
    }
    public static void SourceQueueBuffers(uint sourceId, uint[] bufferIds)
    {
        _al.SourceQueueBuffers(sourceId, bufferIds);
    }
    public static void SourceUnqueueBuffers(uint sourceId, uint[] bufferIds)
    {
        _al.SourceUnqueueBuffers(sourceId, bufferIds);
    }
    public static void Play(uint sourceId)
    {
        _al.SourcePlay(sourceId);
    }
    public static void Pause(uint sourceId)
    {
        _al.SourcePause(sourceId);
    }
    public static void Stop(uint sourceId)
    {
        _al.SourceStop(sourceId);
    }
    public static void Rewind(uint sourceId)
    {
        _al.SourceRewind(sourceId);
    }
    
    // Listener management
    public static void SetListenerProperty(ListenerFloat property, float value)
    {
        _al.SetListenerProperty(property, value);
    }
    public static void SetListenerProperty(ListenerFloatArray property, float[] value)
    {
        fixed (float* ptr = value)
            _al.SetListenerProperty(property, ptr);
    }
    public static void SetListenerProperty(ListenerVector3 property, Vector3 value)
    {
        _al.SetListenerProperty(property, value.X, value.Y, value.Z);
    }
    

    public static void Dispose()
    {
        foreach (var (_, context) in _contexts)
            _context.DestroyContext((Context*)context);
        _contexts.Clear();
        
        foreach (var id in _buffers)
            _al.DeleteBuffer(id);
        _buffers.Clear();
        
        foreach (var id in _sources)
            _al.DeleteSource(id);
        _sources.Clear();
        
        _context.Dispose();
        _al.Dispose();
    }
}