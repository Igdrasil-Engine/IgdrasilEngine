

using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Utils.Structures;

public class ChunkedDictionary2DI<T> : ChunkedDictionary<Vector2I, Vector2I, Vector2I, T>
{
    private Vector2I _gridSize = new(1, 1);

    [SerializableField, ShowInInspector]
    public Vector2I GridSize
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
    
    protected override Vector2I Merge(Vector2I global, Vector2I local) =>
        new(
            global.X * GridSize.X + local.X,
            global.Y * GridSize.Y + local.Y
        );

    protected override (Vector2I global, Vector2I local) Split(Vector2I key) =>
    (
        new Vector2I(
            key.X / GridSize.X, 
            key.Y / GridSize.Y
        ),
        new Vector2I(
            key.X % GridSize.X,
            key.Y % GridSize.Y
        )
    );
}