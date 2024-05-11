using IgdrasilEngine.Engine.Graphics;
using OpenTK.Mathematics;
using SFML.Graphics;
using SFML.System;

namespace IgdrasilEngine.Engine.Tilemap;

public class TilemapDrawable<T> : Drawable where T : Tile
{
    private readonly Tilemap<T> _tilemap;

    public TilemapDrawable(Tilemap<T> tilemap)
    {
        _tilemap = tilemap;
    }

    public void Draw(RenderContext context, RenderStates states)
    {
        // Bounding box test
        // var size = _tilemap.GetDrawableSize();
        // var shape = new RectangleShape();
        // shape.FillColor = Color.White;
        // shape.Size = new Vector2f(size.Width, size.Height);
        // shape.Position = new Vector2f(size.Left, size.Top);
        // target.Draw(shape, states);
        
        var takenPositions = _tilemap.GetTakenPositions();
        while (takenPositions.MoveNext())
        {
            var position = takenPositions.Current;
            var tile = _tilemap.GetTile(position);
            if (tile == null) continue;
        
            var tileState = new RenderStates(states);
            tileState.Transform.Translate(new Vector2(
                position.X * _tilemap.GridSize.X,
                position.Y * _tilemap.GridSize.Y
            ));
            target.Draw(SpriteBuffer.Get(tile.Texture), tileState);
        }
    }
}