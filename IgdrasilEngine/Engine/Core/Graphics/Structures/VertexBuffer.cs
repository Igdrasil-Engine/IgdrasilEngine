using System.Runtime.InteropServices;
using OpenTK.Graphics.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Structures;


public class VertexBuffer<T> : IDisposable where T : struct
{
    private readonly int _handle;
    private readonly BufferTarget _target;
    private readonly int _vertexSize;
    public int Index;
    
    private readonly bool _VAOActive;
    private readonly int _vao;
    private readonly HashSet<int> _indexes;
    
    public VertexBuffer(BufferTarget target, bool enableVAO = true)
    {
        _VAOActive = enableVAO;
        if (_VAOActive)
        {
            _indexes = new HashSet<int>();
            _vao = GL.GenVertexArray();
            BindVAO();
        }


        _handle = GL.GenBuffer();
        BindVBO();
        _target = target;
        Index = 0;
        _vertexSize = Marshal.SizeOf<T>();
    }

    public void AddAttribute(int index, int size, 
        VertexAttribPointerType type, 
        bool normalized, int stride, int offset)
    {
        if (!_VAOActive) return;
        BindVAO();
        GL.VertexAttribPointer(index, size, type, normalized, stride, offset);
        _indexes.Add(index);
    }

    public void BindVBO()
    {
        GL.BindBuffer(_target, _handle);
    }
    
    public void BindVAO()
    {
        if (!_VAOActive) return;
        GL.BindVertexArray(_vao);
    }
    public void ReleaseVAO()
    {
        if (!_VAOActive) return;
        GL.BindVertexArray(0);
    }
    public bool EnableAttribute(int index)
    {
        if (!_VAOActive) return false;
        if (!_indexes.Contains(index)) return false;
        GL.EnableVertexAttribArray(index);
        return true;
    }
    public bool DisableAttribute(int index)
    {
        if (!_VAOActive) return false;
        if (!_indexes.Contains(index)) return false;
        GL.DisableVertexAttribArray(index);
        return true;
    }

    public void Load(T[] data, BufferUsageHint hint)
    {
        BindVBO();
        GL.BufferData(_target, data.Length * _vertexSize, data, hint);
    }

    public void Update(int shift, T[] data)
    {
        var size = data.Length * _vertexSize;
        BindVBO();
        GL.BufferSubData(_target, shift, size, data);
        Index = shift + size;
    }

    public void Update(T[] data) => Update(Index, data);
    
    public void ResetIndex()
    {
        Index = 0;
    }

    public void Dispose()
    {
        GL.BindBuffer(_target, 0);
        GL.DeleteBuffer(_handle);
    }
}