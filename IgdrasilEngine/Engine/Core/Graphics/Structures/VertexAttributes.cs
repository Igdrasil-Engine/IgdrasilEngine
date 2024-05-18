using OpenTK.Graphics.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Structures;

public class VertexAttributes
{
    private readonly int _handle;
    private readonly HashSet<int> _indexes;
    
    public VertexAttributes()
    {
        _indexes = new HashSet<int>();
        _handle = GL.GenVertexArray();
        BindVAO();
    }

    public void AddAttribute(int index, int size, 
        VertexAttribPointerType type, 
        bool normalized, int stride, int offset)
    {
        BindVAO();
        GL.VertexAttribPointer(index, size, type, normalized, stride, offset);
        _indexes.Add(index);
    }
    
    public void BindVAO()
    {
        GL.BindVertexArray(_handle);
    }
    public void ReleaseVAO()
    {
        GL.BindVertexArray(0);
    }
    public bool EnableAttribute(int index)
    {
        if (!_indexes.Contains(index)) return false;
        GL.EnableVertexAttribArray(index);
        return true;
    }
    public bool DisableAttribute(int index)
    {
        if (!_indexes.Contains(index)) return false;
        GL.DisableVertexAttribArray(index);
        return true;
    }
}