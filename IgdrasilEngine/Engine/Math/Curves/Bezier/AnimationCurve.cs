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
        while (true)
        {
            var avg = (maxT + minT) * 0.5f;
            var pos = GetPointRaw(avg);
            if (System.Math.Abs(pos.X - t) < 1e-3f)
                return pos.Y;

            if (pos.X > t) maxT = avg;
            else minT = avg;
        }
    }

    public IEnumerable<float> GetProbabilityInverse(float y)
    {
        var scale = 0f;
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
            var d = curr.Position.Y;
            scale += 0.25f * a + b / 3 + 0.5f * c + d;
        }
        
        var results = new HashSet<float>();
        var pos = y * scale;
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
            var d = curr.Position.Y;

            if (MathF.Abs(a) < 1e-5f)
            {
                if (MathF.Abs(b) < 1e-5f)
                { 
                    var ic = c * 0.5f;
                    
                    var bq = d / ic;
                    var cq = -pos / ic;
                    var D = bq * bq - 4 * cq; 
                    if (D < 0) continue;
                    var sD = MathF.Sqrt(D);
                    var num = (-bq + sD) / 2;
                    if (num is >= 0 and <= 1) results.Add(Bezier(curr, next, num).X);
                    num = (-bq - sD) / 2;
                    if (num is >= 0 and <= 1) results.Add(Bezier(curr, next, num).X);
                    pos -= ic + d;
                }
                else
                { 
                    var ib = b / 3;
                    var ic = 0.5f * c;
                    foreach (var num in SolveCubicEquation(ic / ib, d / ib, -pos / ib))
                        if (num is >= 0 and <= 1)
                            results.Add(Bezier(curr, next, num).X);
                    pos -= ib + ic + d;
                }
                
            }
            else
            {
                var ia = 0.25f * a;
                var ib = b / 3;
                var ic = 0.5f * c;
                
                foreach (var (real, imaginary) in SolveQuarticEquation(ib / ia, ic / ia, d / ia,-pos / ia))
                    if (MathF.Abs(imaginary) < 1e-5f && real is >= 0 and <= 1)
                        results.Add(Bezier(curr, next, real).X);
                pos -= ia + ib + ic + d;
            }
            if (pos < 0) break;
        }

        return results;
    }

    private static IEnumerable<(float, float)> SolveQuarticEquation(float a, float b, float c, float d)
    {
        var a3 = -b;
        var b3 = a * c -4f * d;
        var c3 = -a * a * d - c * c + 4f * b * d;
        var roots = SolveCubicEquation(a3, b3, c3);
        
        float q1, q2, p1, p2, sqD;
        var y = roots.MaxBy(MathF.Abs);
        var D = y * y - 4 * d;
        if (MathF.Abs(D) < 1e-5f)
        {
            q1 = q2 = y * 0.5f;
            // g1+g2 = a && g1+g2 = b-y   <=>   g^2 - a*g + b-y = 0    (p === g)
            D = a*a - 4*(b-y);
            if(MathF.Abs(D) < 1e-5f) //in other words - D==0
                p1 = p2 = a * 0.5f;
            else
            {
                sqD = MathF.Sqrt(D);
                p1 = (a + sqD) * 0.5f;
                p2 = (a - sqD) * 0.5f;
            }
        }
        else
        {
            sqD = MathF.Sqrt(D);
            q1 = (y + sqD) * 0.5f;
            q2 = (y - sqD) * 0.5f;
            // g1+g2 = a && g1*h2 + g2*h1 = c       ( && g === p )  Krammer
            p1 = (a*q1-c)/(q1-q2);
            p2 = (c-a*q2)/(q1-q2);
        }
        var results = new HashSet<(float, float)>();
        
        // solving quadratic eq. - x^2 + p1*x + q1 = 0
        D = p1*p1 - 4*q1;
        if(D < 0.0)
        {
            var real = -p1 * 0.5f;
            var imaginary = MathF.Sqrt(-D) * 0.5f;
            results.Add((real, imaginary));
            results.Add((real, -imaginary));
        }
        else
        {
            sqD = MathF.Sqrt(D);
            results.Add(((-p1 + sqD) * 0.5f, 0));
            results.Add(((-p1 - sqD) * 0.5f, 0));
        }
        
        // solving quadratic eq. - x^2 + p2*x + q2 = 0
        D = p2*p2 - 4*q2;
        if(D < 0.0)
        {
            var imaginary = MathF.Sqrt(-D) * 0.5f;
            var real = -p2 * 0.5f;
            results.Add((real, imaginary));
            results.Add((real, -imaginary));
        }
        else
        {
            sqD = MathF.Sqrt(D);
            results.Add(((-p2 + sqD) * 0.5f, 0));
            results.Add(((-p2 - sqD) * 0.5f, 0));
        }
        
        return results;
    }
    private static IEnumerable<float> SolveCubicEquation(float a, float b, float c)
    {
        var a2 = a * a;
        var ad3 = a / 3;
        var results = new HashSet<float>();
        var Q = (a2 - 3 * b) / 9;
        var Q3 = Q * Q * Q;
        var R = (a * (2 * a2 - 9 * b) + 27 * c) / 54;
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
                results.Add(t);
                t = q * MathF.Cos(f + pi23) - ad3;
                results.Add(t);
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
                        var p = a2 * a / 27;
                        t = -MathF.Pow(c - p, 1f / 3) - ad3;
                        break;
                    }
                }

                break;
            default:
            {
                var r = MathF.Sign(R) * MathF.Sqrt(Q);
                t = -2 * r - ad3;
                results.Add(t);
                t = r - ad3;
                break;
            }
        }
        results.Add(t);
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