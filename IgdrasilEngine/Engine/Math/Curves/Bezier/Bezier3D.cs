using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Curves.Bezier;

public class Bezier3D : Curve<Vector3, Bezier3D.Point>
{
    public override Vector3 Compute(float t)
    {
        var pos = t * (Count - 2);
        var i = (int)pos;
        t = pos - i;
        return Bezier(this[i], this[i + 1], t);
    }

    private static Vector3 Bezier(Point p0, Point p1, float t)
    {
        var p0w = p0.Position + Vector3.Forward * p0.Rotation * p0.WeightForward;
        var p1w = p1.Position - Vector3.Forward * p1.Rotation * p0.WeightBack;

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
    }
}