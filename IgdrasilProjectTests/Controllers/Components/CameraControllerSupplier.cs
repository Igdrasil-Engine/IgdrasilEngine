using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Tilemap;

namespace IgdrasilProjectTests.Controllers.Components;

public class CameraControllerSupplier<T> : Component where T : Tile
{
    [SerializableField, ShowInInspector] public float MovementSpeed = 1.0f;
    [SerializableField, ShowInInspector] public float ZoomSpeed = 1.0f;
    [SerializableField, ShowInInspector] public Tilemap<T> Tilemap;
    [SerializableField, ShowInInspector] public CursorControllerSupplier<T> Cursor;
    [SerializableField] public float Zoom = 1.0f;
}