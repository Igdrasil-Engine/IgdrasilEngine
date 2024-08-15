using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Curves.Bezier;

public class AnimationCurve : Curve<float, AnimationCurve.Point>
{
    public AnimationCurve()
    {
    }

    public AnimationCurve(IEnumerable<Point> points) : base(points)
    {
    }

    public override void Add(Point point)
    {
        base.Add(point);
        Points.Sort((p1, p2) => p1.Position.X.CompareTo(p2.Position.X));
    }

    public override float Compute(float t)
    {
        var point = this[0];
        if (t < point.Position.X)
        {
            var prev = point.Position - new Vector2(
                MathF.Cos(point.Angle),
                MathF.Sin(point.Angle)
            ) * point.WeightBack;
            var factor = Math.InverseLerp(prev.X, point.Position.X, t);
            return Math.Lerp(prev.Y, point.Position.Y, factor);
        }
        
        point = this[Count - 1];
        if (t > point.Position.X)
        {
            var next = point.Position + new Vector2(
                MathF.Cos(point.Angle),
                MathF.Sin(point.Angle)
            ) * point.WeightForward;
            var factor = Math.InverseLerp(point.Position.X, next.X, t);
            return Math.Lerp(point.Position.Y, next.Y, factor);
        }
        
        var minT = 0f;
        var maxT = 1f;
        while (true) {
            var avg = (maxT + minT) * 0.5f;
            var pos = GetPointRaw(avg);
            if (System.Math.Abs(pos.X - t) < 1e-3f) 
                return pos.Y;
            
            if (pos.X > t) maxT = avg;
            else minT = avg;
        }
    }

    public IEnumerable<float> GetInverse(float y)
    {
        var results = new HashSet<float>();
        for (var i = 0; i < Count - 1; i++)
        {
            var curr = this[i];
            var next = this[i + 1];
            var delta = MathF.Abs(curr.Position.Y - next.Position.Y);
            var p0w = curr.Position.Y + MathF.Sin(curr.Angle) * delta * curr.WeightForward;
            var p1w = next.Position.Y - MathF.Sin(next.Angle) * delta * next.WeightBack;
           
            var a = 3 * (p0w - p1w) + next.Position.Y - curr.Position.Y;
            var b = 3 * (curr.Position.Y - 2 * p0w + p1w);
            var c = 3 * (p0w - curr.Position.Y);
            var d = curr.Position.Y - y;
            
            var av = b / a;
            var av2 = av * av;
            var ad3 = av / 3;
            var bv = c / a;
            var cv = d / a;

            var Q = (av2 - 3 * bv) / 9;
            var Q3 = Q * Q * Q;
            var R = (av * (2 * av2 - 9 * bv) + 27 * cv) / 54;
            var S = Q3 - R * R;
            float t;
            switch (S)
            {
                case > 0:
                {
                    var f = MathF.Acos(R / MathF.Sqrt(Q3)) / 3;
                    const float pi23 = MathF.PI * 2 / 3;
                    var q = -2 * MathF.Sqrt(Q);
                    t = q * MathF.Cos(f) - ad3;
                    if (t is >= 0 and <= 1) results.Add(Bezier(curr, next, t).X);
                    t = q * MathF.Cos(f + pi23) - ad3;
                    if (t is >= 0 and <= 1) results.Add(Bezier(curr, next, t).X);
                    t = q * MathF.Cos(f - pi23) - ad3;
                    break;
                }
                case < 0:
                    switch (Q)
                    {
                        case > 0:
                        {
                            var f = MathF.Acosh(MathF.Abs(R) / MathF.Sqrt(Q3)) / 3;
                            t = -2 * MathF.Sign(R) * MathF.Sqrt(Q) * MathF.Cosh(f) - ad3;
                            break;
                        }
                        case < 0:
                        {
                            var f = MathF.Asinh(MathF.Abs(R) / MathF.Sqrt(MathF.Abs(Q3))) / 3;
                            t = -2 * MathF.Sign(R) * MathF.Sqrt(MathF.Abs(Q)) * MathF.Sinh(f) - ad3;
                            break;
                        }
                        default:
                        {
                            var p = av2 * av / 27;
                            t = -MathF.Pow(cv - p, 1f / 3) - ad3;
                            break;
                        }
                    }
                    break;
                default:
                {
                    var r = MathF.Sign(R) * MathF.Sqrt(Q);
                    t = -2 * r - ad3;
                    if (t is >= 0 and <= 1) results.Add(Bezier(curr, next, t).X);
                    t = r - ad3;
                    break;
                }
            }

            if (t is >= 0 and <= 1) results.Add(Bezier(curr, next, t).X);
        }
        return results;
    }

    
    public Vector2 GetPoint(float t)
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
                return Vector2.Lerp(prev, this[0].Position, t);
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
        return GetPointRaw(t);
    }
    private Vector2 GetPointRaw(float t)
    {
        var pos = t * (Count - 1);
        var i = (int)pos;
        t = pos - i;
        return Bezier(this[i], this[i + 1], t);
    }


    private static Vector2 Bezier(Point p0, Point p1, float t)
    {
        var delta = Vector2.Abs(p0.Position - p1.Position);
        var p0w = p0.Position + new Vector2(
                MathF.Cos(p0.Angle),
                MathF.Sin(p0.Angle)
            ) * delta * p0.WeightForward;
        var p1w = p1.Position - new Vector2(
            MathF.Cos(p1.Angle),
            MathF.Sin(p1.Angle)
        ) * delta * p1.WeightBack;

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
        private float _weightForward;
        private float _weightBack;

        public float WeightForward
        {
            get => _weightForward;
            set => _weightForward = MathF.Min(1, MathF.Max(-1, value));
        }
        public float WeightBack
        {
            get => _weightBack;
            set => _weightBack = MathF.Min(1, MathF.Max(-1, value));
        }

        public Point(Vector2 position, float angle, float weightForward, float weightBack)
        {
            Position = position;
            Angle = angle;
            WeightForward = weightForward;
            WeightBack = weightBack;
        }
    }
}