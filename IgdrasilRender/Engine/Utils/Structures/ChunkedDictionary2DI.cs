

using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Utils.Structures;

public class ChunkedDictionary2DI<T> : ChunkedDictionary<IVector2, IVector2, IVector2, T>
{
    private IVector2 _gridSize = new(1, 1);

    [SerializableField, ShowInInspector]
    public IVector2 GridSize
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
    
    protected override IVector2 Merge(IVector2 global, IVector2 local) =>
        new(
            global.X * GridSize.X + local.X,
            global.Y * GridSize.Y + local.Y
        );

    protected override (IVector2 global, IVector2 local) Split(IVector2 key) =>
    (
        new IVector2(
            key.X / GridSize.X, 
            key.Y / GridSize.Y
        ),
        new IVector2(
            key.X % GridSize.X,
            key.Y % GridSize.Y
        )
    );
}