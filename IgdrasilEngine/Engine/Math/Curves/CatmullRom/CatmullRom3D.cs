
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Curves.CatmullRom;

public class CatmullRom3D : Curve<Vector3, Vector3>
{
    public CatmullRom3D()
    {
    }

    public CatmullRom3D(IEnumerable<Vector3> points) : base(points)
    {
    }
    public override Vector3 Compute(float t)
    {
        var pos = t * (Count - 4);
        var i = (int)pos;
        t = pos - i;
        return CatmullRom(this[i], this[i + 1], this[i + 2], this[i + 3], t);
    }
    private static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        var t2 = t * t;
        var t3 = t2 * t;

        return 0.5f * (2 * p1 + (-p0 + p2) * t +
                       (2 * p0 - 5 * p1 + 4 * p2 - p3) * t2 +
                       (-p0 + 3 * p1 - 3 * p2 + p3) * t3);
    }
}