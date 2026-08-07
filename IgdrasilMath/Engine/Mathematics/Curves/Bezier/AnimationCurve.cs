using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Mathematics.Curves.Bezier
{
    /// <summary>
    /// Представляет анимационную кривую на основе кривых Безье.
    /// </summary>
    public class AnimationCurve : Curve<float, AnimationCurve.Point, float>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="AnimationCurve"/>.
        /// </summary>
        public AnimationCurve() {}
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="AnimationCurve"/> с заданными контрольными точками.
        /// </summary>
        /// <param name="points">Контрольные точки для кривой.</param>
        public AnimationCurve(IEnumerable<Point> points) : base(points) { }
        /// <summary>
        /// Добавляет контрольную точку и сортирует их по оси X.
        /// </summary>
        /// <param name="point">Контрольная точка для добавления.</param>
        public override void Add(Point point)
        {
            base.Add(point);
            Points.Sort((p1, p2) => p1.Position.X.CompareTo(p2.Position.X));
        }
        /// <summary>
        /// Вычисляет значение кривой Безье в заданной точке t.
        /// </summary>
        /// <param name="t">Параметр t, определяющий положение на кривой.</param>
        /// <returns>Вычисленное значение кривой в точке t.</returns>
        public override float Compute(float t)
        {
            var point = this[0];
            if (t < point.Position.X)
            {
                var prev = point.Position - new FVector2(
                    MathF.Cos(point.Angle),
                    MathF.Sin(point.Angle)
                ) * point.WeightBack;
                var factor = MathUtils.InverseLerp(prev.X, point.Position.X, t);
                return MathUtils.Lerp(prev.Y, point.Position.Y, factor);
            }

            point = this[Count - 1];
            if (t > point.Position.X)
            {
                var next = point.Position + new FVector2(
                    MathF.Cos(point.Angle),
                    MathF.Sin(point.Angle)
                ) * point.WeightForward;
                var factor = MathUtils.InverseLerp(point.Position.X, next.X, t);
                return MathUtils.Lerp(point.Position.Y, next.Y, factor);
            }

            var minT = 0f;
            var maxT = 1f;
            while (true)
            {
                var avg = (maxT + minT) * 0.5f;
                var pos = GetPointRaw(avg);
                if (Math.Abs(pos.X - t) < 1e-3f)
                    return pos.Y;

                if (pos.X > t) maxT = avg;
                else minT = avg;
            }
        }
        /// <summary>
        /// Вычисляет все значения X для заданного Y на кривой Безье.
        /// </summary>
        /// <param name="y">Значение Y для обратного вычисления.</param>
        /// <returns>Коллекция значений X, соответствующих заданному Y.</returns>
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
                var d = curr.Position.Y;
                float t;
                const int rounds = 10;
                if (a != 0)
                {
                    var roots = SolveSquareEquation(3 * a, 2 * b, c).ToArray();
                    switch (roots.Length)
                    {
                        case 0:
                        {
                            t = IterativeSolving(
                                x => InverseApprox3(y, x, a, b, c, d),
                                0.5f, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(Bezier(curr, next, t).X);
                            break;
                        }
                        case 1:
                        {
                            t = IterativeSolving(
                                x => InverseApprox3(y, x, a, b, c, d),
                                roots[0] - 1, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(Bezier(curr, next, t).X);

                            t = IterativeSolving(
                                x => InverseApprox3(y, x, a, b, c, d),
                                roots[0] + 1, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(Bezier(curr, next, t).X);
                            break;
                        }
                        default:
                        {
                            if (roots[0] > roots[1])
                                (roots[0], roots[1]) = (roots[1], roots[0]);
                            t = IterativeSolving(
                                x => InverseApprox3(y, x, a, b, c, d),
                                roots[0] - 1, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(Bezier(curr, next, t).X);

                            var mid = 0.5f * (roots[0] + roots[1]);
                            t = IterativeSolving(
                                x => InverseApprox3(y, x, a, b, c, d),
                                mid, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(Bezier(curr, next, t).X);

                            t = IterativeSolving(
                                x => InverseApprox3(y, x, a, b, c, d),
                                roots[1] + 1, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(Bezier(curr, next, t).X);
                            break;
                        }
                    }

                    y -= next.Position.Y;
                    if (y < 0) break;
                    continue;
                }

                if (b != 0)
                {
                    var root = 0.5f * c / b;
                    t = IterativeSolving(
                        x => InverseApprox2(y, x, b, c, d),
                        root, rounds
                    );
                    if (t is >= 0 and <= 1)
                        results.Add(Bezier(curr, next, t).X);

                    y -= next.Position.Y;
                    if (y < 0) break;
                    continue;
                }
                if (c == 0) continue;
                t = (y - d) / c;
                if (t is >= 0 and <= 1)
                    results.Add(Bezier(curr, next, t).X);
            
                y -= next.Position.Y;
                if (y < 0) break;

            }

            return results;
        }
        /// <summary>
        /// Итеративно решает уравнение с помощью метода.
        /// </summary>
        /// <param name="func">Функция для решения.</param>
        /// <param name="x0">Начальное приближение.</param>
        /// <param name="roundCount">Количество итераций.</param>
        /// <returns>Приближенное решение уравнения.</returns>
        private static float IterativeSolving(Func<float, float> func, float x0, int roundCount)
        {
            for (var i = 0; i < roundCount; i++) 
                x0 = func.Invoke(x0);
            return x0;
        }
        /// <summary>
        /// Обратное приближение для кубической функции.
        /// </summary>
        /// <param name="y">Значение Y для обратного вычисления.</param>
        /// <param name="x0">Начальное приближение.</param>
        /// <param name="a">Коэффициент при x^2.</param>
        /// <param name="b">Коэффициент при x.</param>
        /// <param name="c">Свободный член.</param>
        /// <returns>Приближенное значение X.</returns>
        private static float InverseApprox2(float y, float x0, float a, float b, float c)
        {
            var f = x0 * (a * x0 + b) + c;
            var der = 2 * a * x0 + b;
            return x0 + (y - f) / der;
        }
        /// <summary>
        /// Обратное приближение для кубической функции.
        /// </summary>
        /// <param name="y">Значение Y для обратного вычисления.</param>
        /// <param name="x0">Начальное приближение.</param>
        /// <param name="a">Коэффициент при x^3.</param>
        /// <param name="b">Коэффициент при x^2.</param>
        /// <param name="c">Коэффициент при x.</param>
        /// <param name="d">Свободный член.</param>
        /// <returns>Приближенное значение X.</returns>
        private static float InverseApprox3(float y, float x0, float a, float b, float c, float d)
        {
            var x02 = x0 * x0;
            var f = x02 * (a * x0 + b) + c * x0 + d;
            var der = x0 * (3 * a * x0 + 2 * b) + c;
            return x0 + (y - f) / der;
        }
        /// <summary>
        /// Обратное приближение для четвертой степени функции.
        /// </summary>
        /// <param name="y">Значение Y для обратного вычисления.</param>
        /// <param name="x0">Начальное приближение.</param>
        /// <param name="a">Коэффициент при x^4.</param>
        /// <param name="b">Коэффициент при x^3.</param>
        /// <param name="c">Коэффициент при x^2.</param>
        /// <param name="d">Коэффициент при x.</param>
        /// <param name="e">Свободный член.</param>
        /// <returns>Приближенное значение X.</returns>
        private static float InverseApprox4(float y, float x0, float a, float b, float c, float d, float e)
        {
            var x02 = x0 * x0;
            var f = x0 * (x02 * (a * x0 + b) + c * x0 + d) + e;
            var der = x02 * (4 * a * x0 + 3 * b) + 2 * c * x0 + d;
            return x0 + (y - f) / der;
        }
        /// <summary>
        /// Решает уравнение четвертой степени.
        /// </summary>
        /// <param name="a">Коэффициент при x^4.</param>
        /// <param name="b">Коэффициент при x^3.</param>
        /// <param name="c">Коэффициент при x^2.</param>
        /// <param name="d">Коэффициент при x.</param>
        /// <param name="e">Свободный член.</param>
        /// <returns>Коллекция корней уравнения.</returns>
        private static IEnumerable<(float, float)> SolveQuarticEquation(float a, float b, float c, float d, float e)
        {
            var a1 = b / a;
            var b1 = c / a;
            var c1 = d / a;
            var d1 = e / a;
        
            var a3 = -b1;
            var b3 = a1 * c1 -4f * d1;
            var c3 = -a1 * a1 * d1 - c1 * c1 + 4f * b1 * d1;
            var roots = SolveCubicEquation(1, a3, b3, c3);
        
            float q1, q2, p1, p2, sqD;
            var y = roots.MaxBy(MathF.Abs);
            var D = y * y - 4 * d1;
            if (MathF.Abs(D) < 1e-5f)
            {
                q1 = q2 = y * 0.5f;
                // g1+g2 = a && g1+g2 = b-y   <=>   g^2 - a*g + b-y = 0    (p === g)
                D = a1*a1 - 4*(b1-y);
                if(MathF.Abs(D) < 1e-5f) //in other words - D==0
                    p1 = p2 = a1 * 0.5f;
                else
                {
                    sqD = MathF.Sqrt(D);
                    p1 = (a1 + sqD) * 0.5f;
                    p2 = (a1 - sqD) * 0.5f;
                }
            }
            else
            {
                sqD = MathF.Sqrt(D);
                q1 = (y + sqD) * 0.5f;
                q2 = (y - sqD) * 0.5f;
                // g1+g2 = a && g1*h2 + g2*h1 = c       ( && g === p )  Krammer
                p1 = (a1*q1-c1)/(q1-q2);
                p2 = (c1-a1*q2)/(q1-q2);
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
        /// <summary>
        /// Решает кубическое уравнение.
        /// </summary>
        /// <param name="a">Коэффициент при x^3.</param>
        /// <param name="b">Коэффициент при x^2.</param>
        /// <param name="c">Коэффициент при x.</param>
        /// <param name="d">Свободный член.</param>
        /// <returns>Коллекция корней уравнения.</returns>
        private static IEnumerable<float> SolveCubicEquation(float a, float b, float c, float d)
        {
            var a1 = b / a;
            var b1 = c / a;
            var c1 = d / a;
        
            var a2 = a1 * a1;
            var ad3 = a1 / 3;
            var results = new HashSet<float>();
            var Q = (a2 - 3 * b1) / 9;
            var Q3 = Q * Q * Q;
            var R = (a1 * (2 * a2 - 9 * b1) + 27 * c1) / 54;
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
                            var p = a2 * a1 / 27;
                            t = -MathF.Pow(c1 - p, 1f / 3) - ad3;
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
        /// <summary>
        /// Решает квадратное уравнение.
        /// </summary>
        /// <param name="a">Коэффициент при x^2.</param>
        /// <param name="b">Коэффициент при x.</param>
        /// <param name="c">Свободный член.</param>
        /// <returns>Коллекция корней уравнения.</returns>
        private static IEnumerable<float> SolveSquareEquation(float a, float b, float c)
        {
            var D = b * b - 4 * a * c;
            var div = 2 * a;
            switch (D)
            {
                case < 0:
                    return null;
                case 0:
                    return new[]
                    {
                        -b / div
                    };
                default:
                {
                    var sD = MathF.Sqrt(D);
                    return new[]
                    {
                        -(b + sD) / div,
                        -(b - sD) / div
                    };
                }
            }
        }
    
        /// <summary>
        /// Вычисляет точку на кривой Безье в заданной точке t.
        /// </summary>
        /// <param name="t">Параметр кривой, обычно в диапазоне от 0 до 1.</param>
        /// <returns>Координаты точки на кривой Безье.</returns>
        public FVector2 GetPoint(float t)
        {
            switch (t)
            {
                case < 0:
                {
                    var point = this[0];
                    var prev = point.Position - new FVector2(
                        MathF.Cos(point.Angle),
                        MathF.Sin(point.Angle)
                    ) * point.WeightBack;
                    return FVector2.Lerp(prev, this[0].Position, t);
                }
                case > 1:
                {
                    var point = this[Count - 1];
                    var next = point.Position + new FVector2(
                        MathF.Cos(point.Angle),
                        MathF.Sin(point.Angle)
                    ) * point.WeightForward;
                    return FVector2.Lerp(point.Position, next, t - 1);
                }
            }
            return GetPointRaw(t);
        }
        /// <summary>
        /// Вычисляет точку на кривой Безье в заданной точке t без учета выхода за пределы.
        /// </summary>
        /// <param name="t">Параметр кривой, обычно в диапазоне от 0 до 1.</param>
        /// <returns>Координаты точки на кривой Безье.</returns>
        private FVector2 GetPointRaw(float t)
        {
            var pos = t * (Count - 1);
            var i = (int)pos;
            t = pos - i;
            return Bezier(this[i], this[i + 1], t);
        }

        /// <summary>
        /// Вычисляет точку на кривой Безье между двумя контрольными точками в заданной точке t.
        /// </summary>
        /// <param name="p0">Первая контрольная точка.</param>
        /// <param name="p1">Вторая контрольная точка.</param>
        /// <param name="t">Параметр кривой, обычно в диапазоне от 0 до 1.</param>
        /// <returns>Координаты точки на кривой Безье.</returns>
        private static FVector2 Bezier(Point p0, Point p1, float t)
        {
            var delta = FVector2.Abs(p0.Position - p1.Position);
            var p0w = p0.Position + new FVector2(
                MathF.Cos(p0.Angle),
                MathF.Sin(p0.Angle)
            ) * delta * p0.WeightForward;
            var p1w = p1.Position - new FVector2(
                MathF.Cos(p1.Angle),
                MathF.Sin(p1.Angle)
            ) * delta * p1.WeightBack;

            var l0 = FVector2.Lerp(p0.Position, p0w, t);
            var l1 = FVector2.Lerp(p0w, p1w, t);
            var l2 = FVector2.Lerp(p1w, p1.Position, t);
            var l01 = FVector2.Lerp(l0, l1, t);
            var l12 = FVector2.Lerp(l1, l2, t);
            return FVector2.Lerp(l01, l12, t);
        }
    
        /// <summary>
        /// Представляет контрольную точку кривой Безье.
        /// </summary>
        public struct Point
        {
            /// <summary>
            /// Позиция точки.
            /// </summary>
            public FVector2 Position;
            /// <summary>
            /// Угол направления точки в радианах.
            /// </summary>
            public float Angle;
            /// <summary>
            /// Вес влияния контрольной точки вперед.
            /// </summary>
            private float _weightForward;
            /// <summary>
            /// Вес влияния контрольной точки назад.
            /// </summary>
            private float _weightBack;

            /// <summary>
            /// Вес влияния контрольной точки вперед.
            /// </summary>
            public float WeightForward
            {
                get => _weightForward;
                set => _weightForward = MathF.Min(1, MathF.Max(-1, value));
            }
            /// <summary>
            /// Вес влияния контрольной точки назад.
            /// </summary>
            public float WeightBack
            {
                get => _weightBack;
                set => _weightBack = MathF.Min(1, MathF.Max(-1, value));
            }
            /// <summary>
            /// Инициализирует новый экземпляр класса <see cref="Point"/>.
            /// </summary>
            /// <param name="position">Позиция точки.</param>
            /// <param name="angle">Угол направления точки в радианах.</param>
            /// <param name="weightForward">Вес влияния контрольной точки вперед.</param>
            /// <param name="weightBack">Вес влияния контрольной точки назад.</param>
            public Point(FVector2 position, float angle, float weightForward, float weightBack)
            {
                Position = position;
                Angle = angle;
                WeightForward = weightForward;
                WeightBack = weightBack;
            }
        }
    }
}