using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Curves.Bezier;

public class Bezier2D : Curve<Vector2, Bezier2D.Point>
{
    public override Vector2 Compute(float t)
    {
        var pos = t * (Count - 2);
        var i = (int)pos;
        t = pos - i;
        return Bezier(this[i], this[i + 1], t);
    }

    private static Vector2 Bezier(Point p0, Point p1, float t)
    {
        var p0w = p0.Position + new Vector2(
                MathF.Cos(p0.Angle),
                MathF.Sin(p0.Angle)
            ) * p0.WeightForward;
        var p1w = p1.Position - new Vector2(
            MathF.Cos(p0.Angle),
            MathF.Sin(p0.Angle)
        ) * p0.WeightBack;

        var l0 = Vector2.Lerp(p0.Position, p0w, t);
        var l1 = Vector2.Lerp(p0w, p1w, t);
        var l2 = Vector2.Lerp(p1w, p1.Position, t);
        var l01 = Vector2.Lerp(l0, l1, t);
        var l12 = Vector2.Lerp(l1, l2, t);
        return Vector2.Lerp(l01, l12, t);
    }
    
    
    public struct Point
    {
        public Vector2 Position;
        public float Angle;
        public float WeightForward;
        public float WeightBack;
    }
}