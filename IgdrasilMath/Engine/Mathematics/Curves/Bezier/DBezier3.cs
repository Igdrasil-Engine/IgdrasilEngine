
using IgdrasilEngine.Engine.Mathematics.Vectors;


namespace IgdrasilEngine.Engine.Mathematics.Curves.Bezier;




/// <summary>
/// Catmull-Rom spline curve implementation for DVector3.
/// </summary>
public class DBezier3 : Curve<DVector3, DBezier3.Point, double> {
    /// <summary>
    /// Initializes a new instance of the <see cref="DBezier3"/> struct.
    /// </summary>
    public DBezier3()
    {
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="DBezier3"/> struct with control points.
    /// </summary>
    public DBezier3(IEnumerable<Point> points) : base(points)
    {
    }
    /// <summary>
    /// Computes the Bezier curve point at parameter t.
    /// </summary>
    /// <param name="t">The parameter t, ranging from 0 to 1.</param>
    /// <returns>The computed point on the Bezier curve.</returns>
    public override DVector3 Compute(double t)
    {
        switch (t)
        {
            case < 0:
            {
                var point = this[0];
                var prev = point.Position - point.WeightBack;
                return DVector3.Lerp(prev, point.Position, t);
            }
            case > 1:
            {
                var point = this[Count - 1];
                var next = point.Position + point.WeightForward;
                return DVector3.Lerp(point.Position, next, t - 1);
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
    private static DVector3 Bezier(Point p0, Point p1, double t)
    {
        var p0w = p0.Position + p0.WeightForward;
        var p1w = p1.Position - p1.WeightBack;

        var l0 = DVector3.Lerp(p0.Position, p0w, t);
        var l1 = DVector3.Lerp(p0w, p1w, t);
        var l2 = DVector3.Lerp(p1w, p1.Position, t);
        var l01 = DVector3.Lerp(l0, l1, t);
        var l12 = DVector3.Lerp(l1, l2, t);
        return DVector3.Lerp(l01, l12, t);
    }

    /// <summary>
    /// Represents a control point for the Bezier curve.
    /// </summary>
    public struct Point
    {
        public DVector3 Position;
        public DVector3 WeightForward;
        public DVector3 WeightBack;

        public Point(DVector3 position, DVector3 weightForward, DVector3 weightBack)
        {
            Position = position;
            WeightForward = weightForward;
            WeightBack = weightBack;
        }
    }
}