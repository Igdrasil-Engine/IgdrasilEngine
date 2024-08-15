using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Curves.Bezier;

public class Bezier2D : Curve<Vector2, Bezier2D.Point>
{
    public Bezier2D()
    {
    }

    public Bezier2D(IEnumerable<Point> points) : base(points)
    {
    }
    public override Vector2 Compute(float t)
    {
        switch (t)
        {
            case < 0:
            {
                var point = this[0];
                var prev = point.Position - new Vector2(
                    MathF.Cos(point.Angle),
                    MathF.Sin(point.Angle)
                ) * point.WeightBack;
                return Vector2.Lerp(prev, point.Position, t);
            }
            case > 1:
            {
                var point = this[Count - 1];
                var next = point.Position + new Vector2(
                    MathF.Cos(point.Angle),
                    MathF.Sin(point.Angle)
                ) * point.WeightForward;
                return Vector2.Lerp(point.Position, next, t - 1);
            }
        }
        var pos = t * (Count - 1);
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
            MathF.Cos(p1.Angle),
            MathF.Sin(p1.Angle)
        ) * p1.WeightBack;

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
        
        public Point(Vector2 position, float weightForward, float weightBack, float angle)
        {
            WeightForward = weightForward;
            WeightBack = weightBack;
            Position = position;
            Angle = angle;
        }
    }
}