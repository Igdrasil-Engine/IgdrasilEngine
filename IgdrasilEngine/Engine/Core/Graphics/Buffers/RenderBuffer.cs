using IgdrasilEngine.Engine.Exceptions;
using OpenTK.Graphics.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Buffers;

public class RenderBuffer : IDisposable
{
    private readonly Dictionary<string, (int, BufferTarget)> _buffers = new();
    private readonly Dictionary<string, int> _bufferIndex = new();
    
    private readonly Dictionary<string, (int, int, int)> _attributes = new();
    private readonly SortedSet<int> _occupied = new();

    public void AddBuffer(string name, BufferTarget target)
    {
        var buffer = GL.GenBuffer();
        GL.BindBuffer(target, buffer);

        RemoveBuffer(name);
        _buffers[name] = (buffer, target);
        _bufferIndex[name] = 0;
    }
    public bool TryAddBuffer(string name, BufferTarget target)
    {
        if (_buffers.ContainsKey(name)) return false;
        var buffer = GL.GenBuffer();
        GL.BindBuffer(target, buffer);
        _buffers[name] = (buffer, target);
        _bufferIndex[name] = 0;
        return true;
    }
    public void RemoveBuffer(string name)
    {
        if (!_buffers.ContainsKey(name)) return;
        var (buffer, target) = _buffers[name];
        GL.BindBuffer(target, 0);
        GL.DeleteBuffer(buffer);
        _buffers.Remove(name);
        _bufferIndex.Remove(name);
    }
    public void BindBuffer(string name)
    {
        if (!_buffers.ContainsKey(name)) return;
        var (buffer, target) = _buffers[name];
        GL.BindBuffer(target, buffer);
    }
    public void SetBufferIndex(string name, int pos)
    { 
        if (!_buffers.ContainsKey(name)) return;
        _bufferIndex[name] = pos;
    }
    public int GetBufferIndex(string name) => _bufferIndex.GetValueOrDefault(name);
    public IEnumerator<string> Buffers() => _buffers.Keys.GetEnumerator();

    public void LoadBuffer(string name, int size, IntPtr data, BufferUsageHint hint)
    {
        if (!_buffers.ContainsKey(name)) return;
        var (buffer, target) = _buffers[name];
        GL.BindBuffer(target, buffer);
        GL.BufferData(target, size, data, hint);
    }
    public void LoadBuffer(string name, int size, ref IntPtr data, BufferUsageHint hint)
    {
        if (!_buffers.ContainsKey(name)) return;
        var (buffer, target) = _buffers[name];
        GL.BindBuffer(target, buffer);
        GL.BufferData(target, size, data, hint);
    }
    public void LoadBuffer<T>(string name, int size, ref T[] data, BufferUsageHint hint) where T : struct
    {
        if (!_buffers.ContainsKey(name)) return;
        var (buffer, target) = _buffers[name];
        GL.BindBuffer(target, buffer);
        GL.BufferData(target, size, data, hint);
    }
    public void LoadBuffer<T>(string name, int size, T[] data, BufferUsageHint hint) where T : struct
    {
        if (!_buffers.ContainsKey(name)) return;
        var (buffer, target) = _buffers[name];
        GL.BindBuffer(target, buffer);
        GL.BufferData(target, size, data, hint);
    }
    public void LoadBuffer<T>(string name, int size, T[,] data, BufferUsageHint hint) where T : struct
    {
        if (!_buffers.ContainsKey(name)) return;
        var (buffer, target) = _buffers[name];
        GL.BindBuffer(target, buffer);
        GL.BufferData(target, size, data, hint);
    }
    public void LoadBuffer<T>(string name, int size, ref T[,] data, BufferUsageHint hint) where T : struct
    {
        if (!_buffers.ContainsKey(name)) return;
        var (buffer, target) = _buffers[name];
        GL.BindBuffer(target, buffer);
        GL.BufferData(target, size, data, hint);
    }
    
    public void UpdateBuffer(string name, int offset, int size, IntPtr data)
    {
        if (!_buffers.ContainsKey(name)) return;
        var (buffer, target) = _buffers[name];
        GL.BindBuffer(target, buffer);
        GL.BufferSubData(target, offset, size, data);
    }
    public void UpdateBuffer(string name, int offset, int size, ref IntPtr data)
    {
        if (!_buffers.ContainsKey(name)) return;
        var (buffer, target) = _buffers[name];
        GL.BindBuffer(target, buffer);
        GL.BufferSubData(target, offset, size, data);
    }
    public void UpdateBuffer<T>(string name, int offset, int size, T[] data) where T : struct
    {
        if (!_buffers.ContainsKey(name)) return;
        var (buffer, target) = _buffers[name];
        GL.BindBuffer(target, buffer);
        GL.BufferSubData(target, offset, size, data);
    }
    public void UpdateBuffer<T>(string name, int offset, int size, ref T[] data) where T : struct
    {
        if (!_buffers.ContainsKey(name)) return;
        var (buffer, target) = _buffers[name];
        GL.BindBuffer(target, buffer);
        GL.BufferSubData(target, offset, size, data);
    }
    public void UpdateBuffer<T>(string name, int offset, int size, T[,] data) where T : struct
    {
        if (!_buffers.ContainsKey(name)) return;
        var (buffer, target) = _buffers[name];
        GL.BindBuffer(target, buffer);
        GL.BufferSubData(target, offset, size, data);
    }
    public void UpdateBuffer<T>(string name, int offset, int size, ref T[,] data) where T : struct
    {
        if (!_buffers.ContainsKey(name)) return;
        var (buffer, target) = _buffers[name];
        GL.BindBuffer(target, buffer);
        GL.BufferSubData(target, offset, size, data);
    }
    
    public void AddAttribute(string name, int index, int size, 
        VertexAttribPointerType type, bool normalized, 
        int stride, int offset)
    {
        if (_occupied.Contains(index))
            throw new RenderEngineException("Attempt to add attribute with occupied attribute index!");
            
        var hash = HashCode.Combine(index, size, type, normalized, stride, offset);
        if (_attributes.TryGetValue(name, out var attribute))
        {
            if (attribute.Item2 == hash) return;
            throw new RenderEngineException("Multiple instances with one attribute name!");
        }
            
        var array = GL.GenVertexArray();
        GL.BindVertexArray(array);
        GL.VertexAttribPointer(index, size, type, normalized, stride, offset);
        
        _occupied.Add(index);
        _attributes[name] = (array, index, hash);
    }
    public void RemoveAttribute(string name)
    {  
        if (!_attributes.ContainsKey(name)) return;
        var array = _attributes[name];
        GL.DeleteVertexArray(array.Item2);
        
        _occupied.Remove(array.Item1);
        _attributes.Remove(name);
    }
    public void EnableAttribute(string name)
    {
        if (!_attributes.ContainsKey(name)) return;
        GL.EnableVertexAttribArray(_attributes[name].Item1);
    }
    public void DisableAttribute(string name)
    {
        if (!_attributes.ContainsKey(name)) return;
        GL.DisableVertexAttribArray(_attributes[name].Item1);
    }
    public int GetAttributeID(string name)
    {
        if (!_attributes.ContainsKey(name)) return -1;
        return _attributes[name].Item1;
    }
    public IEnumerator<string> Attributes() => _attributes.Keys.GetEnumerator();
    
    public void Dispose()
    {
        foreach (var key in _buffers.Keys) RemoveBuffer(key);
        foreach (var key in _attributes.Keys) RemoveAttribute(key);
    }
}