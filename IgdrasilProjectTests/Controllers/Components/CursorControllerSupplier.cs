using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Tilemap;

namespace IgdrasilProjectTests.Controllers.Components;

public class CursorControllerSupplier<T> : Component where T : Tile
{
    [SerializableField] public Camera State;
    [SerializableField] public Tilemap<T> Tilemap;
    [SerializableField] public CursorType Type;

    public enum CursorType
    {
        Free,
        Tilemap
    }
}