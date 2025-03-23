

using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Utils.Structures;

public class ChunkedDictionary3D<T> : ChunkedDictionary<Vector3, Vector3I, Vector3, T>
{
    private Vector3 _gridSize = new(1, 1, 1);

    [SerializableField, ShowInInspector]
    public Vector3 GridSize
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
    
    protected override Vector3 Merge(Vector3I global, Vector3 local) =>
        new(
            (global.X + local.X) * GridSize.X,
            (global.Y + local.Y) * GridSize.Y,
            (global.Z + local.Z) * GridSize.Z
        );

    protected override (Vector3I global, Vector3 local) Split(Vector3 key)
    {
        var x = key.X / GridSize.X;
        var y = key.Y / GridSize.Y;
        var z = key.Z / GridSize.Z;
        var cx = (int)x;
        var cy = (int)y;
        var cz = (int)z;
        return (
            new Vector3I(cx, cy, cz),
            new Vector3(x - cx, y - cy, z - cz)
        );
    }
}