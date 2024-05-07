using IgdrasilEngine.Engine.Components;
using IgdrasilEngine.Engine.Components.Render;
using IgdrasilEngine.Engine.Core.ECS;
using IgdrasilEngine.Engine.Core.Graphics;
using SFML.Graphics;
using SFML.System;
using Transform = SFML.Graphics.Transform;

namespace IgdrasilEngine.Engine.Systems;

public class TilemapRenderer : Core.ECS.System
{
    public override void Render(Entity entity, RenderTarget target)
    {
        var drawable = entity.GetFirstComponent<DrawableData>();
        if (drawable == null) return;
        var tilemap = entity.GetFirstComponent<Tilemap>();
        if (tilemap == null) return;
        var transform = entity.GetFirstComponent<Components.Transform>();
        if (transform == null) return;

        var states = new RenderStates(drawable.RenderStates);
        transform.Apply(ref states.Transform);
        var takenPositions = tilemap.GetTakenPositions();
        while (takenPositions.MoveNext())
        {
            var position = takenPositions.Current;
            var tile = tilemap.GetTileTexture(position);
            if (tile == null) continue;

            var tileState = new RenderStates(drawable.RenderStates);
            tileState.Transform.Translate(new Vector2f(
                position.X * tilemap.GridSize.X,
                position.Y * tilemap.GridSize.Y
            ));
            target.Draw(SpriteBuffer.Get(tile), tileState);
        }
    }
}