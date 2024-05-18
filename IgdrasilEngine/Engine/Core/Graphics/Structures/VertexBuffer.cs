using System.Runtime.InteropServices;
using OpenTK.Graphics.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Structures;


public class VertexBuffer<T> : IDisposable where T : struct
{
    private readonly int _handle;
    private readonly BufferTarget _target;
    private readonly int _vertexSize;
    public int Index;
    
    public VertexBuffer(BufferTarget target)
    {
        _handle = GL.GenBuffer();
        BindVBO();
        _target = target;
        Index = 0;
        _vertexSize = Marshal.SizeOf<T>();
    }
    public void BindVBO()
    {
        GL.BindBuffer(_target, _handle);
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