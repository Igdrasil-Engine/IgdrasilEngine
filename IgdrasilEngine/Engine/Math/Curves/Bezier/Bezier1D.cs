using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Curves.Bezier;

public class Bezier1D : Curve<float, Bezier1D.Point>
{
    public Bezier1D()
    {
    }

    public Bezier1D(IEnumerable<Point> points) : base(points)
    {
    }
    public override float Compute(float t)
    {
        switch (t)
        {
            case < 0:
            {
                var point = this[0];
                var prev = point.Position - point.WeightBack;
                return MathUtils.Lerp(prev, point.Position, t);
            }
            case > 1:
            {
                var point = this[Count - 1];
                var next = point.Position + point.WeightForward;
                return MathUtils.Lerp(point.Position, next, t - 1);
            }
        }
        var pos = t * (Count - 1);
        var i = (int)pos;
        t = pos - i;
        return Bezier(this[i], this[i + 1], t);
    }

    private static float Bezier(Point p0, Point p1, float t)
    {
        var p0w = p0.Position + p0.WeightForward;
        var p1w = p1.Position - p1.WeightBack;

        var l0 = MathUtils.Lerp(p0.Position, p0w, t);
        var l1 = MathUtils.Lerp(p0w, p1w, t);
        var l2 = MathUtils.Lerp(p1w, p1.Position, t);
        var l01 = MathUtils.Lerp(l0, l1, t);
        var l12 = MathUtils.Lerp(l1, l2, t);
        return MathUtils.Lerp(l01, l12, t);
    }
    
    
    public struct Point
    {
        public float Position;
        public float WeightForward;
        public float WeightBack;

        public Point(float position, float weightForward, float weightBack)
        {
            Position = position;
            WeightForward = weightForward;
            WeightBack = weightBack;
        }
    }
}