using System.Runtime.InteropServices;
using OpenTK.Graphics.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Structures.Render;


public class VertexBuffer<T> : IDisposable where T : unmanaged
{
    private readonly int _handle;
    private readonly BufferTarget _target;
    private readonly int _vertexSize;
    public int Index;
    
    public VertexBuffer(BufferTarget target)
    {
        _handle = GL.GenBuffer();
        Bind();
        _target = target;
        Index = 0;
        _vertexSize = Marshal.SizeOf<T>();
    }
    public void Bind()
    {
        GL.BindBuffer(_target, _handle);
    }
    public void Load(T[] data, BufferUsage hint)
    {
        Bind();
        GL.BufferData(_target, data, hint);
    }

    public void Update(int shift, T[] data)
    {
        Bind();
        GL.BufferSubData(_target, shift, data);
        Index = shift + data.Length * _vertexSize;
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