using OpenTK.Graphics.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Structures.Render;

public class VertexAttributes
{
    private readonly int _handle;
    private readonly HashSet<uint> _indexes;
    
    public VertexAttributes()
    {
        _indexes = new HashSet<uint>();
        _handle = GL.GenVertexArray();
        Bind();
    }

    public void AddAttribute(uint index, int size, 
        VertexAttribPointerType type, 
        bool normalized, int stride, int offset)
    {
        Bind();
        GL.VertexAttribPointer(index, size, type, normalized, stride, offset);
        _indexes.Add(index);
    }
    
    public void Bind()
    {
        GL.BindVertexArray(_handle);
    }
    public void ReleaseVAO()
    {
        GL.BindVertexArray(0);
    }
    public bool EnableAttribute(uint index)
    {
        if (!_indexes.Contains(index)) return false;
        GL.EnableVertexAttribArray(index);
        return true;
    }
    public bool DisableAttribute(uint index)
    {
        if (!_indexes.Contains(index)) return false;
        GL.DisableVertexAttribArray(index);
        return true;
    }
}