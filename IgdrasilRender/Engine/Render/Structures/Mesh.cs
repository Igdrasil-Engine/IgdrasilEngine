using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.Render.Structures;

public class Mesh
{
    [SerializableField, ShowInInspector] public Vertex[] Vertices { get; set; }
    [SerializableField, ShowInInspector] public uint[] Triangles { get; set; }

    private bool _dirty;
    public void MarkDirty() => _dirty = true;
    public bool IsDirty() => _dirty;
}