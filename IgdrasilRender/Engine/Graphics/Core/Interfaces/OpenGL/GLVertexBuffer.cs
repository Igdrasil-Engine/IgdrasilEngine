using System.Runtime.InteropServices;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core.Interfaces.OpenGL;


public class GLVertexBuffer<T> : IVertexBuffer<T> where T : unmanaged
{
    private readonly uint _buffer;
    private readonly GL _gl;
    private readonly BufferTargetARB _target;
    private readonly int _vertexSize;
    private uint _index;

    public uint Index
    {
        get => (uint)(_index / _vertexSize); 
        set => _index = (uint)(value * _vertexSize);
    }
    
    internal GLVertexBuffer(GL gl, BufferTargetARB target)
    {
        _gl = gl;
        _buffer = gl.GenBuffer();
        Bind();
        _target = target;
        _index = 0;
        Index = 0;
        _vertexSize = Marshal.SizeOf<T>();
    }
    public void Bind()
    {
        _gl.BindBuffer(_target, _buffer);
    }

    public void Unbind()
    {
        _gl.BindBuffer(_target, 0);
    }

    public void Load(ReadOnlySpan<T> data, BufferUsageARB hint)
    {
        Bind();
        _gl.BufferData(_target, data, hint);
    }

    public void Update(uint shift, ReadOnlySpan<T> data)
    {
        Bind();
        _gl.BufferSubData(_target, new IntPtr(shift), data);
        _index = shift + (uint)(data.Length * _vertexSize);
    }

    public void Update(ReadOnlySpan<T> data) => Update(_index, data);
    
    public void ResetIndex()
    {
        _index = 0;
    }

    public void Dispose()
    {
        Unbind();
        _gl.DeleteBuffer(_buffer);
    }

    public uint GetPointer() => _index;
}