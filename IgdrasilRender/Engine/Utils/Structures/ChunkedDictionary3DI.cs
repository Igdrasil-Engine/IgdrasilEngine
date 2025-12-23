

using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Utils.Structures;

public class ChunkedDictionary3DI<T> : ChunkedDictionary<IVector3, IVector3, IVector3, T>
{
    private IVector3 _gridSize = new(1, 1, 1);

    [SerializableField, ShowInInspector]
    public IVector3 GridSize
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
    
    protected override IVector3 Merge(IVector3 global, IVector3 local) =>
        new(
            global.X * GridSize.X + local.X,
            global.Y * GridSize.Y + local.Y,
            global.Z * GridSize.Z + local.Z
        );

    protected override (IVector3 global, IVector3 local) Split(IVector3 key) =>
    (
        new IVector3(
            key.X / GridSize.X, 
            key.Y / GridSize.Y, 
            key.Z / GridSize.Z
        ),
        new IVector3(
            key.X % GridSize.X,
            key.Y % GridSize.Y,
            key.Z % GridSize.Z
        )
    );
}