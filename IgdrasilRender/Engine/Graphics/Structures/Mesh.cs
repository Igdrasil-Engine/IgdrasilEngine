using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Utils.Listenable;

namespace IgdrasilEngine.Engine.Graphics.Structures;

public class Mesh
{
    private ListenableArray<Vertex> _vertices = [];
    private ListenableArray<uint> _triangles = [];

    [SerializableField, ShowInInspector]
    public Vertex[] Vertices
    {
        get => _vertices.ToArray();
        set {
            _vertices.RemoveOnChangedListener(MarkDirty);
            _vertices = new ListenableArray<Vertex>(value);
            _vertices.AddOnChangedListener(MarkDirty);
        }
    }
    [SerializableField, ShowInInspector] public uint[] Triangles 
    {
        get => _triangles.ToArray();
        set {
            _triangles.RemoveOnChangedListener(MarkDirty);
            _triangles = new ListenableArray<uint>(value);
            _triangles.AddOnChangedListener(MarkDirty);
        }
    }

    private void MarkDirty() => _dirty = true;
    private bool _dirty;
    public bool IsDirty() => _dirty;
}