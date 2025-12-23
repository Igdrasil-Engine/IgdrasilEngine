

using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Utils.Structures;

public class ChunkedDictionary3D<T> : ChunkedDictionary<FVector3, IVector3, FVector3, T>
{
    private FVector3 _gridSize = new(1, 1, 1);

    [SerializableField, ShowInInspector]
    public FVector3 GridSize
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
    
    protected override FVector3 Merge(IVector3 global, FVector3 local) =>
        new(
            (global.X + local.X) * GridSize.X,
            (global.Y + local.Y) * GridSize.Y,
            (global.Z + local.Z) * GridSize.Z
        );

    protected override (IVector3 global, FVector3 local) Split(FVector3 key)
    {
        var x = key.X / GridSize.X;
        var y = key.Y / GridSize.Y;
        var z = key.Z / GridSize.Z;
        var cx = (int)x;
        var cy = (int)y;
        var cz = (int)z;
        return (
            new IVector3(cx, cy, cz),
            new FVector3(x - cx, y - cy, z - cz)
        );
    }
}