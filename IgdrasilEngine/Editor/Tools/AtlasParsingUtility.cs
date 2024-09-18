using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Editor.Tools;

public class AtlasParsingUtility
{
    private readonly RawImage _atlas;

    public AtlasParsingUtility(RawImage atlas)
    {
        _atlas = atlas;
    }

    public Box2 ExtractUvByRect(Vector2I position, Vector2I size)
    {
        return ExtractUvByPoints(position, position + size);
    }

    public Box2 ExtractUvByPoints(Vector2I point1, Vector2I point2)
    {
        var min = Vector2I.ComponentMin(point1, point2);
        var max = Vector2I.ComponentMax(point1, point2);
        return new Box2(
            (float) min.X / _atlas.Width, 
            (float) min.Y / _atlas.Height,
            (float) max.X / _atlas.Width, 
            (float) max.Y / _atlas.Height
        );
    }

}