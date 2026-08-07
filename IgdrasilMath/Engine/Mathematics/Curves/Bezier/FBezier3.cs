
using IgdrasilEngine.Engine.Mathematics.Vectors;


namespace IgdrasilEngine.Engine.Mathematics.Curves.Bezier;




/// <summary>
/// Catmull-Rom spline curve implementation for FVector3.
/// </summary>
public class FBezier3 : Curve<FVector3, FBezier3.Point, float> {
    /// <summary>
    /// Initializes a new instance of the <see cref="FBezier3"/> struct.
    /// </summary>
    public FBezier3()
    {
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="FBezier3"/> struct with control points.
    /// </summary>
    public FBezier3(IEnumerable<Point> points) : base(points)
    {
    }
    /// <summary>
    /// Computes the Bezier curve point at parameter t.
    /// </summary>
    /// <param name="t">The parameter t, ranging from 0 to 1.</param>
    /// <returns>The computed point on the Bezier curve.</returns>
    public override FVector3 Compute(float t)
    {
        switch (t)
        {
            case < 0:
            {
                var point = this[0];
                var prev = point.Position - point.WeightBack;
                return FVector3.Lerp(prev, point.Position, t);
            }
            case > 1:
            {
                var point = this[Count - 1];
                var next = point.Position + point.WeightForward;
                return FVector3.Lerp(point.Position, next, t - 1);
            }
        }
        var pos = t * (Count - 1);
        var i = (int)pos;
        t = pos - i;
        return Bezier(this[i], this[i + 1], t);
    }
    /// <summary>
    /// Computes the Bezier curve point between two control points at parameter t.
    /// </summary>
    /// <param name="p0">The first control point.</param>
    /// <param name="p1">The second control point.</param>
    /// <param name="t">The parameter t, ranging from 0 to 1.</param>
    /// <returns>The computed point on the Bezier curve.</returns>
    private static FVector3 Bezier(Point p0, Point p1, float t)
    {
        var p0w = p0.Position + p0.WeightForward;
        var p1w = p1.Position - p1.WeightBack;

        var l0 = FVector3.Lerp(p0.Position, p0w, t);
        var l1 = FVector3.Lerp(p0w, p1w, t);
        var l2 = FVector3.Lerp(p1w, p1.Position, t);
        var l01 = FVector3.Lerp(l0, l1, t);
        var l12 = FVector3.Lerp(l1, l2, t);
        return FVector3.Lerp(l01, l12, t);
    }

    /// <summary>
    /// Represents a control point for the Bezier curve.
    /// </summary>
    public struct Point
    {
        public FVector3 Position;
        public FVector3 WeightForward;
        public FVector3 WeightBack;

        public Point(FVector3 position, FVector3 weightForward, FVector3 weightBack)
        {
            Position = position;
            WeightForward = weightForward;
            WeightBack = weightBack;
        }
    }
}