using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Input;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Tilemap;
using IgdrasilEngine.Engine.Transformables;
using IgdrasilProjectTests.Controllers.Components;

namespace IgdrasilProjectTests.Controllers;

public class CursorController<T> : IgdrasilEngine.Engine.ECS.System where T : Tile
{
    public override void OnUpdate(Entity entity, float deltaTime)
    {
        if (!entity.TryGetComponent<FTransform3D>(out var transform)) return;
        var supplier = entity.GetComponent<CursorControllerSupplier<T>>();
        if (supplier == null) return;
        if (!InputSystem.ActiveInputSystem.TryGet<FVector2>("Cursor", out var action) || !action.IsPerforming) return;
        var pos = supplier.State.Viewport?.ScreenToWorld(action.Value);
        if (!pos.HasValue) return;
        
        switch (supplier.Type)
        {
            case CursorControllerSupplier<T>.CursorType.Free:
                transform.Position = new FVector3(pos.Value.X, pos.Value.Y, transform.Position.Z);
                break;
            case CursorControllerSupplier<T>.CursorType.Tilemap:
                var tilePos = supplier.Tilemap.WorldToTilemap(
                    new FVector3(pos.Value.X, pos.Value.Y, 0));
                if (!tilePos.HasValue) return;
                var reconstructed = supplier.Tilemap.TilemapToWorld(tilePos.Value).Value;
                transform.Position = new FVector3(reconstructed.X, reconstructed.Y, transform.Position.Z);
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}