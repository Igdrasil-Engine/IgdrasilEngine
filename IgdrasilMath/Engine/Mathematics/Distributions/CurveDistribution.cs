using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Mathematics.Distributions
{
    /// <summary>
    /// Кривая распределения на основе кубического Безье с весами на контрольных точках
    /// </summary>
    public class CurveDistribution : IDistribution
    {
        /// <summary>
        /// Начальная точка кривой и вес влияния контрольной точки
        /// </summary>
        [SerializableField, ShowInInspector] public FVector2 StartPoint;
        /// <summary>
        /// Вес влияния контрольной точки в начале кривой
        /// </summary>
        [SerializableField, ShowInInspector] public float StartWeight;
        /// <summary>
        /// Конечная точка кривой и вес влияния контрольной точки
        /// </summary>
        [SerializableField, ShowInInspector] public FVector2 EndPoint;
        /// <summary>
        /// Вес влияния контрольной точки в конце кривой
        /// </summary>
        [SerializableField, ShowInInspector] public float EndWeight;
        /// <summary>
        /// Инициализирует кривую распределения с заданными точками и весами
        /// </summary>
        /// <param name="startPoint">Начальная точка кривой</param>
        /// <param name="startWeight">Вес влияния контрольной точки в начале кривой</param>
        /// <param name="endPoint">Конечная точка кривой</param>
        /// <param name="endWeight">Вес влияния контрольной точки в конце кривой</param>
        public CurveDistribution(FVector2 startPoint, float startWeight, FVector2 endPoint, float endWeight)
        {
            StartPoint = startPoint;
            StartWeight = startWeight;
            EndPoint = endPoint;
            EndWeight = endWeight;
        }

        /// <summary>
        /// Вычисляет значение распределения в заданной точке x
        /// </summary>
        /// <param name="x">Точка, в которой вычисляется значение распределения</param>
        /// <returns>Значение распределения в точке x</returns>
        public float Compute(float x)
        {
            var p0w = StartPoint.Y + StartWeight;
            var p1w = EndPoint.Y - EndWeight;
        
        
            var a = 3 * (p0w - p1w) + EndPoint.Y - StartPoint.Y;
            var b = 3 * (StartPoint.Y - 2 * p0w + p1w);
            var c = 3 * (p0w - StartPoint.Y);
            var d = StartPoint.Y;
        
            var t = (x - StartPoint.X) / (EndPoint.X - StartPoint.X);
            var t02 = t * t;
            return t02 * (a * t + b) + c * t + d;
        }
        /// <summary>
        /// Генерирует случайное значение на основе кривой распределения
        /// </summary>
        /// <param name="random">Генератор случайных чисел</param>
        /// <returns>Случайное значение, сгенерированное на основе кривой распределения</returns>
        public float RandomValue(Random random) => NewRandomValue(random);
        /// <summary>
        /// Генерирует случайное значение на основе кривой распределения
        /// </summary>
        /// <param name="random">Генератор случайных чисел</param>
        /// <returns>Случайное значение, сгенерированное на основе кривой распределения</returns>
        private float NewRandomValue(Random random)
        {
            do {
                var p0w = StartPoint.Y + StartWeight;
                var p1w = EndPoint.Y - EndWeight;

                var a = 3 * (p0w - p1w) + EndPoint.Y - StartPoint.Y;
                var b = 3 * (StartPoint.Y - 2 * p0w + p1w);
                var c = 3 * (p0w - StartPoint.Y);
                var d = StartPoint.Y;

                var scale = 0.25f * a + b / 3 + 0.5f * c + d;
                a *= scale;
                b *= scale;
                c *= scale;
                d *= scale;

                var eb = 3 * a + b;
                var ec = 2 * b + c;
                var ed = c + d;

                IEnumerable<float> roots;
                if (a != 0)
                    roots = SolveCubicEquation(a, eb, ec, ed);
                else if (b != 0)
                    roots = SolveSquareEquation(eb, ec, ed);
                else if (c != 0)
                    roots = new[] { -ec / ed };
                else return random.NextFloat() * (EndPoint.X - StartPoint.X) + StartPoint.X;
            
                var coef = roots.Where(x => x is >= 0 and <= 1).Max(
                    x =>
                    {
                        var x2 = x * x;
                        return (x2 * (a * x + b) + c * x + d) * MathF.Exp(x);
                    });
                var t = random.NextFloat();
                var e = -MathF.Log(0.368f + random.NextFloat() * 0.632f);
                var e2 = e * e;
                if (t < (e2 * (a * e + b) + c * e + d) * MathF.Exp(e) / coef)
                    return e * (EndPoint.X - StartPoint.X) + StartPoint.X;
            } while (true);
        }
        /// <summary>
        /// Генерирует случайное значение на основе кривой распределения (старый метод)
        /// </summary>
        /// <param name="random">Генератор случайных чисел</param>
        /// <returns>Случайное значение, сгенерированное на основе кривой распределения</returns>
        [Obsolete("Use NewRandomValue instead for better performance and accuracy.")]
        private float OldRandomValue(Random random)
        {
            var results = new HashSet<float>();
            do
            {
                var p0w = StartPoint.Y + StartWeight;
                var p1w = EndPoint.Y - EndWeight;

                var a = 3 * (p0w - p1w) + EndPoint.Y - StartPoint.Y;
                var b = 3 * (StartPoint.Y - 2 * p0w + p1w);
                var c = 3 * (p0w - StartPoint.Y);
                var d = StartPoint.Y;

                var y = random.NextFloat() * MathF.Abs(a + b + c + d);


                float t;
                var ia = 0.25f * a;
                var ib = b / 3;
                var ic = 0.5f * c;

                const int rounds = 10;
                if (a != 0)
                {
                    var roots = SolveCubicEquation(a, b, c, d).ToArray();
                    switch (roots.Length)
                    {
                        case 0:
                        {
                            t = IterativeSolving(
                                x => InverseApprox4(y, x, ia, ib, ic, d, 0),
                                0.5f, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(t * (EndPoint.X - StartPoint.X) + StartPoint.X);
                            break;
                        }
                        case 1:
                        {

                            t = IterativeSolving(
                                x => InverseApprox4(y, x, ia, ib, ic, d, 0),
                                roots[0] - 1, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(t * (EndPoint.X - StartPoint.X) + StartPoint.X);


                            t = IterativeSolving(
                                x => InverseApprox4(y, x, ia, ib, ic, d, 0),
                                roots[0] + 1, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(t * (EndPoint.X - StartPoint.X) + StartPoint.X);


                            break;
                        }
                        case 2:
                        {
                            if (roots[0] > roots[1])
                                (roots[0], roots[1]) = (roots[1], roots[0]);
                            t = IterativeSolving(
                                x => InverseApprox4(y, x, ia, ib, ic, d, 0),
                                roots[0] - 1, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(t * (EndPoint.X - StartPoint.X) + StartPoint.X);


                            var mid = 0.5f * (roots[0] + roots[1]);
                            t = IterativeSolving(
                                x => InverseApprox4(y, x, ia, ib, ic, d, 0),
                                mid, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(t * (EndPoint.X - StartPoint.X) + StartPoint.X);

                            t = IterativeSolving(
                                x => InverseApprox4(y, x, ia, ib, ic, d, 0),
                                roots[1] + 1, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(t * (EndPoint.X - StartPoint.X) + StartPoint.X);

                            break;
                        }
                        default:
                        {
                            Array.Sort(roots);

                            t = IterativeSolving(
                                x => InverseApprox4(y, x, ia, ib, ic, d, 0),
                                roots[0] - 1, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(t * (EndPoint.X - StartPoint.X) + StartPoint.X);

                            var mid = 0.5f * (roots[0] + roots[1]);
                            t = IterativeSolving(
                                x => InverseApprox4(y, x, ia, ib, ic, d, 0),
                                mid, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(t * (EndPoint.X - StartPoint.X) + StartPoint.X);

                            mid = 0.5f * (roots[1] + roots[2]);
                            t = IterativeSolving(
                                x => InverseApprox4(y, x, ia, ib, ic, d, 0),
                                mid, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(t * (EndPoint.X - StartPoint.X) + StartPoint.X);

                            t = IterativeSolving(
                                x => InverseApprox4(y, x, ia, ib, ic, d, 0),
                                roots[2] + 1, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(t * (EndPoint.X - StartPoint.X) + StartPoint.X);

                            break;
                        }
                    }

                    y -= ia + ib + ic + d;
                    if (y < 0) break;
                    continue;
                }

                if (b != 0)
                {
                    var roots = SolveSquareEquation(b, c, d).ToArray();
                    switch (roots.Length)
                    {
                        case 0:
                        {
                            t = IterativeSolving(
                                x => InverseApprox3(y, x, ib, ic, d, 0),
                                0.5f, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(t * (EndPoint.X - StartPoint.X) + StartPoint.X);
                            break;
                        }
                        case 1:
                        {
                            t = IterativeSolving(
                                x => InverseApprox3(y, x, ib, ic, d, 0),
                                roots[0] - 1, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(t);


                            t = IterativeSolving(
                                x => InverseApprox3(y, x, ib, ic, d, 0),
                                roots[0] + 1, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(t);

                            break;
                        }
                        default:
                        {
                            if (roots[0] > roots[1])
                                (roots[0], roots[1]) = (roots[1], roots[0]);
                            t = IterativeSolving(
                                x => InverseApprox3(y, x, ib, ic, d, 0),
                                roots[0] - 1, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(t);


                            var mid = 0.5f * (roots[0] + roots[1]);
                            t = IterativeSolving(
                                x => InverseApprox3(y, x, ib, ic, d, 0),
                                mid, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(t * (EndPoint.X - StartPoint.X) + StartPoint.X);

                            t = IterativeSolving(
                                x => InverseApprox3(y, x, ib, ic, d, 0),
                                roots[1] + 1, rounds
                            );
                            if (t is >= 0 and <= 1)
                                results.Add(t * (EndPoint.X - StartPoint.X) + StartPoint.X);

                            break;
                        }
                    }

                    y -= ia + ib + ic + d;
                    if (y < 0) break;
                    continue;
                }

                if (c != 0)
                {
                    var root = 0.5f * d / c;
                    t = IterativeSolving(
                        x => InverseApprox2(y, x, ic, d, 0),
                        root, rounds
                    );
                    if (t is >= 0 and <= 1)
                        results.Add(t * (EndPoint.X - StartPoint.X) + StartPoint.X);


                    y -= ia + ib + ic + d;
                    if (y < 0) break;
                    continue;
                }

                if (d == 0) continue;
                t = y / d;
                if (t is >= 0 and <= 1)
                    results.Add(t * (EndPoint.X - StartPoint.X) + StartPoint.X);
                y -= ia + ib + ic + d;
                if (y < 0) break;

            } while (results.Count == 0);

            return results.ToArray()[random.NextUInt() % results.Count];
        }
        /// <summary>
        /// Итеративное приближение решения уравнения
        /// </summary>
        /// <param name="func">Функция, для которой ищется корень</param>
        /// <param name="x0">Начальное приближение</param>
        /// <param name="roundCount">Количество итераций</param>
        /// <returns>Приближенное решение уравнения</returns>
        private static float IterativeSolving(Func<float, float> func, float x0, int roundCount)
        {
            for (var i = 0; i < roundCount; i++) 
                x0 = func.Invoke(x0);
            return x0;
        }
        /// <summary>
        /// Обратное приближение для квадратного уравнения
        /// </summary>
        /// <param name="y">Значение функции</param>
        /// <param name="x0">Начальное приближение</param>
        /// <param name="a">Коэффициент при x^2</param>
        /// <param name="b">Коэффициент при x</param>
        /// <param name="c">Свободный член</param>
        /// <returns>Приближенное решение уравнения</returns>
        private static float InverseApprox2(float y, float x0, float a, float b, float c)
        {
            var f = x0 * (a * x0 + b) + c;
            var der = 2 * a * x0 + b;
            return x0 + (y - f) / der;
        }
        /// <summary>
        /// Обратное приближение для кубического уравнения
        /// </summary>
        /// <param name="y">Значение функции</param>
        /// <param name="x0">Начальное приближение</param>
        /// <param name="a">Коэффициент при x^3</param>
        /// <param name="b">Коэффициент при x^2</param>
        /// <param name="c">Коэффициент при x</param>
        /// <param name="d">Свободный член</param>
        /// <returns>Приближенное решение уравнения</returns>
        private static float InverseApprox3(float y, float x0, float a, float b, float c, float d)
        {
            var x02 = x0 * x0;
            var f = x02 * (a * x0 + b) + c * x0 + d;
            var der = x0 * (3 * a * x0 + 2 * b) + c;
            return x0 + (y - f) / der;
        }
        /// <summary>
        /// Обратное приближение для четвертого уравнения
        /// </summary>
        /// <param name="y">Значение функции</param>
        /// <param name="x0">Начальное приближение</param>
        /// <param name="a">Коэффициент при x^4</param>
        /// <param name="b">Коэффициент при x^3</param>
        /// <param name="c">Коэффициент при x^2</param>
        /// <param name="d">Коэффициент при x</param>
        /// <param name="e">Свободный член</param>
        /// <returns>Приближенное решение уравнения</returns>
        private static float InverseApprox4(float y, float x0, float a, float b, float c, float d, float e)
        {
            var x02 = x0 * x0;
            var f = x0 * (x02 * (a * x0 + b) + c * x0 + d) + e;
            var der = x02 * (4 * a * x0 + 3 * b) + 2 * c * x0 + d;
            return x0 + (y - f) / der;
        }
        /// <summary>
        /// Решает квадратное уравнение
        /// </summary>
        /// <param name="a">Коэффициент при x^4</param>
        /// <param name="b">Коэффициент при x^3</param>
        /// <param name="c">Коэффициент при x^2</param>
        /// <param name="d">Коэффициент при x</param>
        /// <param name="e">Свободный член</param>
        /// <returns>Корни уравнения</returns>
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
        /// Решает кубическое уравнение
        /// </summary>
        /// <param name="a">Коэффициент при x^3</param>
        /// <param name="b">Коэффициент при x^2</param>
        /// <param name="c">Коэффициент при x</param>
        /// <param name="d">Свободный член</param>
        /// <returns>Корни уравнения</returns>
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
        /// Решает квадратное уравнение
        /// </summary>
        /// <param name="a">Коэффициент при x^2</param>
        /// <param name="b">Коэффициент при x</param>
        /// <param name="c">Свободный член</param>
        /// <returns>Корни уравнения</returns>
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
    }
}