using System.Runtime.InteropServices;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core.Interfaces.OpenGL;


public class VertexBuffer<T> : IDisposable where T : unmanaged
{
    private readonly uint _handle;
    private readonly GL _gl;
    private readonly BufferTargetARB _target;
    private readonly int _vertexSize;
    public uint Index;
    
    public VertexBuffer(GL gl, BufferTargetARB target)
    {
        _gl = gl;
        _handle = gl.GenBuffer();
        Bind();
        _target = target;
        Index = 0;
        _vertexSize = Marshal.SizeOf<T>();
    }
    public void Bind()
    {
        _gl.BindBuffer(_target, _handle);
    }
    public void Load(T[] data, BufferUsageARB hint)
    {
        Bind();
        _gl.BufferData<T>(_target, data, hint);
    }

    public void Update(uint shift, T[] data)
    {
        Bind();
        _gl.BufferSubData<T>(_target, new IntPtr(shift), data);
        Index = shift + (uint)(data.Length * _vertexSize);
    }

    public void Update(T[] data) => Update(Index, data);
    
    public void ResetIndex()
    {
        Index = 0;
    }

    public void Dispose()
    {
        _gl.BindBuffer(_target, 0);
        _gl.DeleteBuffer(_handle);
    }
}