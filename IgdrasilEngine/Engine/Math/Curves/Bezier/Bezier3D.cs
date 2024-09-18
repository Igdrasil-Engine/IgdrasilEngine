using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Curves.Bezier;

public class Bezier3D : Curve<Vector3, Bezier3D.Point>
{
    public Bezier3D()
    {
    }

    public Bezier3D(IEnumerable<Point> points) : base(points)
    {
    }
    public override Vector3 Compute(float t)
    {
        switch (t)
        {
            case < 0:
            {
                var point = this[0];
                var prev = point.Position - Vector3.Forward * point.Rotation * point.WeightBack;
                return Vector3.Lerp(prev, point.Position, t);
            }
            case > 1:
            {
                var point = this[Count - 1];
                var next = point.Position + Vector3.Forward * point.Rotation * point.WeightForward;
                return Vector3.Lerp(point.Position, next, t - 1);
            }
        }
        
        var pos = t * (Count - 1);
        var i = (int)pos;
        t = pos - i;
        return Bezier(this[i], this[i + 1], t);
    }

    private static Vector3 Bezier(Point p0, Point p1, float t)
    {
        var p0w = p0.Position + Vector3.Forward * p0.Rotation * p0.WeightForward;
        var p1w = p1.Position - Vector3.Forward * p1.Rotation * p1.WeightBack;

        var l0 = Vector3.Lerp(p0.Position, p0w, t);
        var l1 = Vector3.Lerp(p0w, p1w, t);
        var l2 = Vector3.Lerp(p1w, p1.Position, t);
        var l01 = Vector3.Lerp(l0, l1, t);
        var l12 = Vector3.Lerp(l1, l2, t);
        return Vector3.Lerp(l01, l12, t);
    }
    
    
    
    
    public struct Point
    {
        public Vector3 Position;
        public Quaternion Rotation;
        public float WeightForward;
        public float WeightBack;

        public Point(Vector3 position, Quaternion rotation, float weightForward, float weightBack)
        {
            Position = position;
            Rotation = rotation;
            WeightForward = weightForward;
            WeightBack = weightBack;
        }
    }
}