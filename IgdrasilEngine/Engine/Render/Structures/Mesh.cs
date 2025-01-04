using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.Render.Structures;

public class Mesh
{
    [SerializableField] public Vertex[] Vertices { get; set; }
    [SerializableField] public uint[] Triangles { get; set; }
}