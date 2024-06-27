

using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core.Interfaces.OpenGL;

public class VertexAttributes
{
    private readonly GL _gl;
    private readonly uint _handle;
    private readonly HashSet<uint> _indexes;
    
    public VertexAttributes(GL gl)
    {
        _gl = gl;
        _indexes = new HashSet<uint>();
        _handle = gl.GenVertexArray();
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
        _gl.BindVertexArray(_handle);
    }
    public void Release()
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
}