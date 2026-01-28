using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Utils.Listenable;

namespace IgdrasilEngine.Engine.Graphics.Structures;
/// <summary>
/// Меш, содержащий вершины и индексы треугольников
/// </summary>
public class Mesh
{
    /// <summary>
    /// Вершины меша
    /// </summary>
    private ListenableArray<Vertex> _vertices = [];
    /// <summary>
    /// Индексы треугольников меша
    /// </summary>
    private ListenableArray<uint> _triangles = [];

    /// <summary>
    /// Вершины меша
    /// </summary>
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

    /// <summary>
    /// Индексы треугольников меша
    /// </summary>
    [SerializableField, ShowInInspector] public uint[] Triangles 
    {
        get => _triangles.ToArray();
        set {
            _triangles.RemoveOnChangedListener(MarkDirty);
            _triangles = new ListenableArray<uint>(value);
            _triangles.AddOnChangedListener(MarkDirty);
        }
    }

    /// <summary>
    /// Пометить меш как измененный
    /// </summary>
    private void MarkDirty() => _dirty = true;
    /// <summary>
    /// Флаг, указывающий, что меш был изменен с момента последней очистки состояния
    /// </summary>
    private bool _dirty;
    /// <summary>
    /// Проверить, был ли меш изменен с момента последней очистки состояния
    /// </summary>
    /// <returns></returns>
    public bool IsDirty() => _dirty;
}