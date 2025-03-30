

using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core.Interfaces.OpenGL;

public class GLVertexAttributes : IVertexAttributes
{
    private readonly GL _gl;
    private readonly uint _array;
    private readonly HashSet<uint> _indexes;
    
    internal GLVertexAttributes(GL gl)
    {
        _gl = gl;
        _indexes = new HashSet<uint>();
        _array = gl.GenVertexArray();
        Bind();
    }

    public void AddAttribute(uint index, int size, 
        VertexAttribPointerType type, 
        bool normalized, uint stride, int offset)
    {
        Bind();
        _gl.VertexAttribPointer(index, size, type, normalized, stride, new IntPtr(offset));
        _indexes.Add(index);
    }

    public void Bind()
    {
        _gl.BindVertexArray(_array);
    }
    public void Unbind()
    {
        _gl.BindVertexArray(0);
    }
    public bool EnableAttribute(uint index)
    {
        if (!_indexes.Contains(index)) return false;
        _gl.EnableVertexAttribArray(index);
        return true;
    }
    public bool DisableAttribute(uint index)
    {
        if (!_indexes.Contains(index)) return false;
        _gl.DisableVertexAttribArray(index);
        return true;
    }

    public void Dispose()
    {
        _gl.DeleteVertexArray(_array);
    }

    public uint GetPointer() => _array;
}