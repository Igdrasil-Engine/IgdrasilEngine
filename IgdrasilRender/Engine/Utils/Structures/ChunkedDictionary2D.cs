

using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Utils.Structures;

public class ChunkedDictionary2D<T> : ChunkedDictionary<Vector2, Vector2I, Vector2, T>
{
    private Vector2 _gridSize = new(1, 1);

    [SerializableField, ShowInInspector]
    public Vector2 GridSize
    {
        get => _gridSize;
        set
        {
            var buffer = this.ToList();
            Clear();
            _gridSize = value;
            buffer.ForEach(pair => Add(pair.Key, pair.Value));
        }
    }
    
    protected override Vector2 Merge(Vector2I global, Vector2 local) =>
        new(
            (global.X + local.X) * GridSize.X,
            (global.Y + local.Y) * GridSize.Y
        );

    protected override (Vector2I global, Vector2 local) Split(Vector2 key)
    {
        var x = key.X / GridSize.X;
        var y = key.Y / GridSize.Y;
        var cx = (int)x;
        var cy = (int)y;
        return (
            new Vector2I(cx, cy),
            new Vector2(x - cx, y - cy)
        );
    }
}