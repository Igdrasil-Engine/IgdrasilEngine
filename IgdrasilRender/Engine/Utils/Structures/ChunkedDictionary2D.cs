

using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Utils.Structures;

public class ChunkedDictionary2D<T> : ChunkedDictionary<FVector2, IVector2, FVector2, T>
{
    private FVector2 _gridSize = new(1, 1);

    [SerializableField, ShowInInspector]
    public FVector2 GridSize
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
    
    protected override FVector2 Merge(IVector2 global, FVector2 local) =>
        new(
            (global.X + local.X) * GridSize.X,
            (global.Y + local.Y) * GridSize.Y
        );

    protected override (IVector2 global, FVector2 local) Split(FVector2 key)
    {
        var x = key.X / GridSize.X;
        var y = key.Y / GridSize.Y;
        var cx = (int)x;
        var cy = (int)y;
        return (
            new IVector2(cx, cy),
            new FVector2(x - cx, y - cy)
        );
    }
}