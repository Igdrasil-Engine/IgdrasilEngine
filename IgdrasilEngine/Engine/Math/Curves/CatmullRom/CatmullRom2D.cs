
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Curves.CatmullRom;

public class CatmullRom2D : Curve<Vector2, Vector2>
{
    public CatmullRom2D()
    {
    }

    public CatmullRom2D(IEnumerable<Vector2> points) : base(points)
    {
    }
    public override Vector2 Compute(float t)
    {
        var pos = t * (Count - 4);
        var i = (int)pos;
        t = pos - i;
        return CatmullRom(this[i], this[i + 1], this[i + 2], this[i + 3], t);
    } private static Vector2 CatmullRom(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
    {
        var t2 = t * t;
        var t3 = t2 * t;

        return 0.5f * (2 * p1 + (-p0 + p2) * t +
                       (2 * p0 - 5 * p1 + 4 * p2 - p3) * t2 +
                       (-p0 + 3 * p1 - 3 * p2 + p3) * t3);
    }
}