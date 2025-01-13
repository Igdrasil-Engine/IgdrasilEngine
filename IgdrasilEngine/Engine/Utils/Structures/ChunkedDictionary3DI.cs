

using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Utils.Structures;

public class ChunkedDictionary3DI<T> : ChunkedDictionary<Vector3I, Vector3I, Vector3I, T>
{
    private Vector3I _gridSize = new(1, 1, 1);

    [SerializableField, ShowInInspector]
    public Vector3I GridSize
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
    
    protected override Vector3I Merge(Vector3I global, Vector3I local) =>
        new(
            global.X * GridSize.X + local.X,
            global.Y * GridSize.Y + local.Y,
            global.Z * GridSize.Z + local.Z
        );

    protected override (Vector3I global, Vector3I local) Split(Vector3I key) =>
    (
        new Vector3I(
            key.X / GridSize.X, 
            key.Y / GridSize.Y, 
            key.Z / GridSize.Z
        ),
        new Vector3I(
            key.X % GridSize.X,
            key.Y % GridSize.Y,
            key.Z % GridSize.Z
        )
    );
}