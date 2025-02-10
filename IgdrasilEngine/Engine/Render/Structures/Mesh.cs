using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.Render.Structures;

public class Mesh
{
    [SerializableField, ShowInInspector] public Vertex[] Vertices { get; set; }
    [SerializableField, ShowInInspector] public uint[] Triangles { get; set; }

    public void MarkDirty()
    {
        IsDirty = true;
    }
    internal bool IsDirty { get; private set; }
}