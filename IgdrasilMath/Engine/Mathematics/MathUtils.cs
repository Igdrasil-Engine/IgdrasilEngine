using IgdrasilEngine.Engine.Mathematics.Boxes;
using IgdrasilEngine.Engine.Mathematics.Lines;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Mathematics
{
    /// <summary>
    /// Утилиты для математических операций
    /// </summary>
    public static class MathUtils
    {
        /// <summary>
        /// Линейная интерполяция между a и b по t
        /// </summary>
        /// <param name="a">Начальное значение</param>
        /// <param name="b">Конечное значение</param>
        /// <param name="t">Параметр интерполяции в диапазоне [0,1]</param>
        /// <returns>Интерполированное значение</returns>
        public static Half Lerp(Half a, Half b, Half t) => a + (b - a) * t;
        /// <summary>
        /// Линейная интерполяция между a и b по t
        /// </summary>
        /// <param name="a">Начальное значение</param>
        /// <param name="b">Конечное значение</param>
        /// <param name="t">Параметр интерполяции в диапазоне [0,1]</param>
        /// <returns>Интерполированное значение</returns>
        public static float Lerp(float a, float b, float t) => a + (b - a) * t;
        /// <summary>
        /// Линейная интерполяция между a и b по t
        /// </summary>
        /// <param name="a">Начальное значение</param>
        /// <param name="b">Конечное значение</param>
        /// <param name="t">Параметр интерполяции в диапазоне [0,1]</param>
        /// <returns>Интерполированное значение</returns>
        public static double Lerp(double a, double b, double t) => a + (b - a) * t;
        /// <summary>
        /// Обратная линейная интерполяция: вычисляет t для значения x между a и b
        /// </summary>
        /// <param name="a">Начальное значение</param>
        /// <param name="b">Конечное значение</param>
        /// <param name="x">Значение для вычисления параметра t</param>
        /// <returns>Параметр интерполяции t в диапазоне [0,1]</returns>
        public static Half InverseLerp(Half a, Half b, Half x)
        {
            var dst = b - a;
            if (dst == Half.Zero) return Half.Zero;
            return (x - a) / dst;
        }
        /// <summary>
        /// Обратная линейная интерполяция: вычисляет t для значения x между a и b
        /// </summary>
        /// <param name="a">Начальное значение</param>
        /// <param name="b">Конечное значение</param>
        /// <param name="x">Значение для вычисления параметра t</param>
        /// <returns>Параметр интерполяции t в диапазоне [0,1]</returns>
        public static float InverseLerp(float a, float b, float x)
        {
            var dst = b - a;
            if (dst == 0) return 0;
            return (x - a) / dst;
        }
        /// <summary>
        /// Обратная линейная интерполяция: вычисляет t для значения x между a и b
        /// </summary>
        /// <param name="a">Начальное значение</param>
        /// <param name="b">Конечное значение</param>
        /// <param name="x">Значение для вычисления параметра t</param>
        /// <returns>Параметр интерполяции t в диапазоне [0,1]</returns>
        public static double InverseLerp(double a, double b, double x)
        {
            var dst = b - a;
            if (dst == 0) return 0;
            return (x - a) / dst;
        }
        /// <summary>
        /// Ограничивает значение между min и max
        /// </summary>
        /// <param name="value">Значение для ограничения</param>
        /// <param name="min">Минимальное допустимое значение</param>
        /// <param name="max">Максимальное допустимое значение</param>
        /// <returns>Ограниченное значение</returns>
        public static float Clamp(this float value, float min, float max)
        {
            return MathF.Min(max, MathF.Max(min, value));
        }
        /// <summary>
        /// Ограничивает значение между min и max
        /// </summary>
        /// <param name="value">Значение для ограничения</param>
        /// <param name="min">Минимальное допустимое значение</param>
        /// <param name="max">Максимальное допустимое значение</param>
        /// <returns>Ограниченное значение</returns>
        public static double Clamp(this double value, double min, double max)
        {
            return Math.Min(max, Math.Max(min, value));
        }
        /// <summary>
        /// Отражает вектор относительно нормали
        /// </summary>
        /// <param name="vector">Вектор для отражения</param>
        /// <param name="normal">Нормаль для отражения</param>
        /// <returns>Отражённый вектор</returns>
        public static FVector2 Reflect(this FVector2 vector, FVector2 normal)
        {
            var normalLength = 2 * FVector2.Dot(normal, vector) / normal.LengthSquared;
            return vector - normal * normalLength;
        }
        /// <summary>
        /// Отражает вектор относительно нормали
        /// </summary>
        /// <param name="vector">Вектор для отражения</param>
        /// <param name="normal">Нормаль для отражения</param>
        /// <returns>Отражённый вектор</returns>
        public static DVector2 Reflect(this DVector2 vector, DVector2 normal)
        {
            var normalLength = 2 * DVector2.Dot(normal, vector) / normal.LengthSquared;
            return vector - normal * normalLength;
        }
        /// <summary>
        /// Отражает вектор относительно нормали
        /// </summary>
        /// <param name="vector">Вектор для отражения</param>
        /// <param name="normal">Нормаль для отражения</param>
        /// <returns>Отражённый вектор</returns>
        public static FVector3 Reflect(this FVector3 vector, FVector3 normal)
        {
            var normalLength = 2 * FVector3.Dot(normal, vector) / normal.LengthSquared;
            return vector - normal * normalLength;
        }
        /// <summary>
        /// Отражает вектор относительно нормали
        /// </summary>
        /// <param name="vector">Вектор для отражения</param>
        /// <param name="normal">Нормаль для отражения</param>
        /// <returns>Отражённый вектор</returns>
        public static DVector3 Reflect(this DVector3 vector, DVector3 normal)
        {
            var normalLength = 2 * DVector3.Dot(normal, vector) / normal.LengthSquared;
            return vector - normal * normalLength;
        }
        /// <summary>
        /// Вычисляет пересечение линии с осью выравненного ограничивающего прямоугольника
        /// </summary>
        /// <param name="line">Линия для проверки пересечения</param>
        /// <param name="size">Размер ограничивающего прямоугольника</param>
        /// <param name="transform">Матрица трансформации</param>
        /// <returns>Массив параметров пересечения или null, если пересечений нет</returns>
        public static float[]? Intersection(FLine2 line, FVector2 size, FMatrix3x3 transform)
        {
            var delta = line.End - line.Start;
            var rd = new FVector2(transform * new FVector3(delta, 0));
            var ro = new FVector2(transform * new FVector3(line.Start));

            var m = FVector2.One / rd;
            var s = new FVector2(
                rd.X < 0.0 ? 1 : -1,
                rd.Y < 0.0 ? 1 : -1
            );
            var halfSize = s * size * 0.5f;
            var t1 = m * (-ro + halfSize);
            var t2 = m * (-ro - halfSize);

            var tN = MathF.Max(t1.X, t1.Y);
            var tF = MathF.Min(t2.X, t2.Y);

            if (tN > tF || tF < 0 || tN > 1) return null;
        
            return tN < 0 ? [tF] : tF > 1 ? [tN] : [tN, tF];
        }
        /// <summary>
        /// Вычисляет пересечение линии с осью выравненного ограничивающего прямоугольника
        /// </summary>
        /// <param name="line">Линия для проверки пересечения</param>
        /// <param name="size">Размер ограничивающего прямоугольника</param>
        /// <param name="transform">Матрица трансформации</param>
        /// <returns>Массив параметров пересечения или null, если пересечений нет</returns>
        public static double[]? Intersection(DLine2 line, DVector2 size, DMatrix3x3 transform)
        {
            var delta = line.End - line.Start;
            var rd = new DVector2(transform * new DVector3(delta, 0));
            var ro = new DVector2(transform * new DVector3(line.Start));

            var m = DVector2.One / rd;
            var s = new DVector2(
                rd.X < 0.0 ? 1 : -1,
                rd.Y < 0.0 ? 1 : -1
            );
            var halfSize = s * size * 0.5;
            var t1 = m * (-ro + halfSize);
            var t2 = m * (-ro - halfSize);

            var tN = Math.Max(t1.X, t1.Y);
            var tF = Math.Min(t2.X, t2.Y);

            if (tN > tF || tF < 0 || tN > 1) return null;
        
            return tN < 0 ? [tF] : tF > 1 ? [tN] : [tN, tF];
        }
        /// <summary>
        /// Вычисляет пересечение линии с осью выравненного ограничивающего прямоугольника
        /// </summary>
        /// <param name="line">Линия для проверки пересечения</param>
        /// <param name="aabb">Ограничивающий прямоугольник</param>
        /// <returns>Массив параметров пересечения или null, если пересечений нет</returns>
        public static float[]? Intersection(FLine2 line, FBox2 aabb)
        {
            var delta = line.End - line.Start;
            var ro = line.Start - aabb.Center;

            var m = FVector2.One / delta;
            var s = new FVector2(
                delta.X < 0.0 ? 1 : -1,
                delta.Y < 0.0 ? 1 : -1
            );
            var halfSize = s * aabb.HalfSize;
            var t1 = m * (-ro + halfSize);
            var t2 = m * (-ro - halfSize);

            var tN = MathF.Max(t1.X, t1.Y);
            var tF = MathF.Min(t2.X, t2.Y);

            if (tN > tF || tF < 0 || tN > 1) return null;
        
            return tN < 0 ? [tF] : tF > 1 ? new []{ tN } : new[] { tN, tF };
        }
        /// <summary>
        /// Вычисляет пересечение линии с осью выравненного ограничивающего прямоугольника
        /// </summary>
        /// <param name="line">Линия для проверки пересечения</param>
        /// <param name="aabb">Ограничивающий прямоугольник</param>
        /// <returns>Массив параметров пересечения или null, если пересечений нет</returns>
        public static double[]? Intersection(DLine2 line, DBox2 aabb)
        {
            var delta = line.End - line.Start;
            var ro = line.Start - aabb.Center;

            var m = DVector2.One / delta;
            var s = new DVector2(
                delta.X < 0.0 ? 1 : -1,
                delta.Y < 0.0 ? 1 : -1
            );
            var halfSize = s * aabb.HalfSize;
            var t1 = m * (-ro + halfSize);
            var t2 = m * (-ro - halfSize);

            var tN = Math.Max(t1.X, t1.Y);
            var tF = Math.Min(t2.X, t2.Y);

            if (tN > tF || tF < 0 || tN > 1) return null;
        
            return tN < 0 ? [tF] : tF > 1 ? new []{ tN } : new[] { tN, tF };
        }
        /// <summary>
        /// Вычисляет пересечение линии с осью выравненного ограничивающего параллелепипеда
        /// </summary>
        /// <param name="line">Линия для проверки пересечения</param>
        /// <param name="aabb">Ограничивающий параллелепипед</param>
        /// <returns>Массив параметров пересечения или null, если пересечений нет</returns>
        public static float[]? Intersection(FLine3 line, FBox3 aabb)
        {
            var delta = line.End - line.Start;
            var ro = line.Start - aabb.Center;

            var m = FVector3.One / delta;
            var s = new FVector3(
                delta.X < 0.0 ? 1 : -1,
                delta.Y < 0.0 ? 1 : -1,
                delta.Z < 0.0 ? 1 : -1
            );
            var halfSize = s * aabb.HalfSize;
            var t1 = m * (-ro + halfSize);
            var t2 = m * (-ro - halfSize);

            var tN = MathF.Max(t1.X, MathF.Max(t1.Y, t1.Z));
            var tF = MathF.Min(t2.X, MathF.Min(t2.Y, t2.Z));

            if (tN > tF || tF < 0 || tN > 1) return null;
        
            return tN < 0 ? [tF] : tF > 1 ? [tN] : [tN, tF];
        }
        /// <summary>
        /// Вычисляет пересечение линии с осью выравненного ограничивающего параллелепипеда
        /// </summary>
        /// <param name="line">Линия для проверки пересечения</param>
        /// <param name="aabb">Ограничивающий параллелепипед</param>
        /// <returns>Массив параметров пересечения или null, если пересечений нет</returns>
        public static double[]? Intersection(DLine3 line, DBox3 aabb)
        {
            var delta = line.End - line.Start;
            var ro = line.Start - aabb.Center;

            var m = DVector3.One / delta;
            var s = new DVector3(
                delta.X < 0.0 ? 1 : -1,
                delta.Y < 0.0 ? 1 : -1,
                delta.Z < 0.0 ? 1 : -1
            );
            var halfSize = s * aabb.HalfSize;
            var t1 = m * (-ro + halfSize);
            var t2 = m * (-ro - halfSize);

            var tN = Math.Max(t1.X, Math.Max(t1.Y, t1.Z));
            var tF = Math.Min(t2.X, Math.Min(t2.Y, t2.Z));

            if (tN > tF || tF < 0 || tN > 1) return null;
        
            return tN < 0 ? [tF] : tF > 1 ? [tN] : [tN, tF];
        }
        /// <summary>
        /// Вычисляет пересечение линии с осью выравненного ограничивающего параллелепипеда с учётом трансформации
        /// </summary>
        /// <param name="line">Линия для проверки пересечения</param>
        /// <param name="aabb">Ограничивающий параллелепипед</param>
        /// <param name="transform">Матрица трансформации</param>
        /// <returns>Массив параметров пересечения или null, если пересечений нет</returns>
        public static float[]? Intersection(FLine3 line, FBox3 aabb, FMatrix4x4 transform)
        {
            var delta = line.End - line.Start;
            var ro = new FVector3(transform * new FVector4(line.Start));

            var m = FVector3.One / delta;
            var s = new FVector3(
                delta.X < 0.0 ? 1 : -1,
                delta.Y < 0.0 ? 1 : -1,
                delta.Z < 0.0 ? 1 : -1
            );
            var halfSize = s * aabb.HalfSize;
            var t1 = m * (-ro + halfSize);
            var t2 = m * (-ro - halfSize);

            var tN = MathF.Max(t1.X, MathF.Max(t1.Y, t1.Z));
            var tF = MathF.Min(t2.X, MathF.Min(t2.Y, t2.Z));

            if (tN > tF || tF < 0 || tN > 1) return null;
        
            return tN < 0 ? [tF] : tF > 1 ? [tN] : [tN, tF];
        }
        /// <summary>
        /// Вычисляет пересечение линии с осью выравненного ограничивающего параллелепипеда с учётом трансформации
        /// </summary>
        /// <param name="line">Линия для проверки пересечения</param>
        /// <param name="aabb">Ограничивающий параллелепипед</param>
        /// <param name="transform">Матрица трансформации</param>
        /// <returns>Массив параметров пересечения или null, если пересечений нет</returns>
        public static double[]? Intersection(DLine3 line, DBox3 aabb, DMatrix4x4 transform)
        {
            var delta = line.End - line.Start;
            var ro = new DVector3(transform * new DVector4(line.Start));

            var m = DVector3.One / delta;
            var s = new DVector3(
                delta.X < 0.0 ? 1 : -1,
                delta.Y < 0.0 ? 1 : -1,
                delta.Z < 0.0 ? 1 : -1
            );
            var halfSize = s * aabb.HalfSize;
            var t1 = m * (-ro + halfSize);
            var t2 = m * (-ro - halfSize);

            var tN = Math.Max(t1.X, Math.Max(t1.Y, t1.Z));
            var tF = Math.Min(t2.X, Math.Min(t2.Y, t2.Z));

            if (tN > tF || tF < 0 || tN > 1) return null;
        
            return tN < 0 ? [tF] : tF > 1 ? [tN] : [tN, tF];
        }
        /// <summary>
        /// Вычисляет пересечение луча с осью выравненного ограничивающего прямоугольника
        /// </summary>
        /// <param name="ray">Луч для проверки пересечения</param>
        /// <param name="size">Размер ограничивающего прямоугольника</param>
        /// <param name="transform">Матрица трансформации</param>
        /// <returns>Массив параметров пересечения или null, если пересечений нет</returns>
        public static float[]? Intersection(FRay2 ray, FVector2 size, FMatrix3x3 transform)
        {
            var rd = new FVector2(transform * new FVector3(ray.Direction, 0));
            var ro = new FVector2(transform * new FVector3(ray.Origin));

            var m = FVector2.One / rd;
            var s = new FVector2(
                rd.X < 0.0 ? 1 : -1,
                rd.Y < 0.0 ? 1 : -1
            );
            var halfSize = s * size * 0.5f;
            var t1 = m * (-ro + halfSize);
            var t2 = m * (-ro - halfSize);

            var tN = MathF.Max(t1.X, t1.Y);
            var tF = MathF.Min(t2.X, t2.Y);

            if (tN > tF || tF < 0) return null;

            return tN < 0 ? [tF] : [tN, tF];
        }
        /// <summary>
        /// Вычисляет пересечение луча с осью выравненного ограничивающего прямоугольника
        /// </summary>
        /// <param name="ray">Луч для проверки пересечения</param>
        /// <param name="size">Размер ограничивающего прямоугольника</param>
        /// <param name="transform">Матрица трансформации</param>
        /// <returns>Массив параметров пересечения или null, если пересечений нет</returns>
        public static double[]? Intersection(DRay2 ray, DVector2 size, DMatrix3x3 transform)
        {
            var rd = new DVector2(transform * new DVector3(ray.Direction, 0));
            var ro = new DVector2(transform * new DVector3(ray.Origin));

            var m = DVector2.One / rd;
            var s = new DVector2(
                rd.X < 0.0 ? 1 : -1,
                rd.Y < 0.0 ? 1 : -1
            );
            var halfSize = s * size * 0.5f;
            var t1 = m * (-ro + halfSize);
            var t2 = m * (-ro - halfSize);

            var tN = Math.Max(t1.X, t1.Y);
            var tF = Math.Min(t2.X, t2.Y);

            if (tN > tF || tF < 0) return null;

            return tN < 0 ? [tF] : [tN, tF];
        }
        /// <summary>
        /// Вычисляет пересечение луча с осью выравненного ограничивающего прямоугольника
        /// </summary>
        /// <param name="ray">Луч для проверки пересечения</param>
        /// <param name="aabb">Ограничивающий прямоугольник</param>
        /// <returns>Массив параметров пересечения или null, если пересечений нет</returns>
        public static float[]? Intersection(FRay2 ray, FBox2 aabb)
        {
            var ro = ray.Origin - aabb.Center;

            var m = FVector2.One / ray.Direction;
            var s = new FVector2(
                ray.Direction.X < 0.0 ? 1 : -1,
                ray.Direction.Y < 0.0 ? 1 : -1
            );
        
            var halfSize = s * aabb.HalfSize;
            var t1 = m * (-ro + halfSize);
            var t2 = m * (-ro - halfSize);

            var tN = MathF.Max(t1.X, t1.Y);
            var tF = MathF.Min(t2.X, t2.Y);

            if (tN > tF || tF < 0) return null;

            return tN < 0 ? [tF] : [tN, tF];
        }
        /// <summary>
        /// Вычисляет пересечение луча с осью выравненного ограничивающего прямоугольника
        /// </summary>
        /// <param name="ray">Луч для проверки пересечения</param>
        /// <param name="aabb">Ограничивающий прямоугольник</param>
        /// <returns>Массив параметров пересечения или null, если пересечений нет</returns>
        public static double[]? Intersection(DRay2 ray, DBox2 aabb)
        {
            var ro = ray.Origin - aabb.Center;

            var m = DVector2.One / ray.Direction;
            var s = new DVector2(
                ray.Direction.X < 0.0 ? 1 : -1,
                ray.Direction.Y < 0.0 ? 1 : -1
            );
        
            var halfSize = s * aabb.HalfSize;
            var t1 = m * (-ro + halfSize);
            var t2 = m * (-ro - halfSize);

            var tN = Math.Max(t1.X, t1.Y);
            var tF = Math.Min(t2.X, t2.Y);

            if (tN > tF || tF < 0) return null;

            return tN < 0 ? [tF] : [tN, tF];
        }
        /// <summary>
        /// Вычисляет пересечение луча с осью выравненного ограничивающего параллелепипеда
        /// </summary>
        /// <param name="ray">Луч для проверки пересечения</param>
        /// <param name="aabb">Ограничивающий параллелепипед</param>
        /// <returns>Массив параметров пересечения или null, если пересечений нет</returns>
        public static float[]? Intersection(FRay3 ray, FBox3 aabb)
        {
            var ro = ray.Origin - aabb.Center;

            var m = FVector3.One / ray.Direction;
            var s = new FVector3(
                ray.Direction.X < 0.0 ? 1 : -1,
                ray.Direction.Y < 0.0 ? 1 : -1,
                ray.Direction.Z < 0.0 ? 1 : -1
            );
        
            var halfSize = s * aabb.HalfSize;
            var t1 = m * (-ro + halfSize);
            var t2 = m * (-ro - halfSize);

            var tN = MathF.Max(t1.X, MathF.Max(t1.Y, t1.Z));
            var tF = MathF.Min(t2.X, MathF.Min(t2.Y, t2.Z));

            if (tN > tF || tF < 0) return null;

            return tN < 0 ? [tF] : [tN, tF];
        }
        /// <summary>
        /// Вычисляет пересечение луча с осью выравненного ограничивающего параллелепипеда
        /// </summary>
        /// <param name="ray">Луч для проверки пересечения</param>
        /// <param name="aabb">Ограничивающий параллелепипед</param>
        /// <returns>Массив параметров пересечения или null, если пересечений нет</returns>
        public static double[]? Intersection(DRay3 ray, DBox3 aabb)
        {
            var ro = ray.Origin - aabb.Center;

            var m = DVector3.One / ray.Direction;
            var s = new DVector3(
                ray.Direction.X < 0.0 ? 1 : -1,
                ray.Direction.Y < 0.0 ? 1 : -1,
                ray.Direction.Z < 0.0 ? 1 : -1
            );
        
            var halfSize = s * aabb.HalfSize;
            var t1 = m * (-ro + halfSize);
            var t2 = m * (-ro - halfSize);

            var tN = Math.Max(t1.X, Math.Max(t1.Y, t1.Z));
            var tF = Math.Min(t2.X, Math.Min(t2.Y, t2.Z));

            if (tN > tF || tF < 0) return null;

            return tN < 0 ? [tF] : [tN, tF];
        }
        /// <summary>
        /// Вычисляет пересечение прямоугольных коробок с учётом трансформаций
        /// </summary>
        /// <param name="aSize">Размер первой коробки</param>
        /// <param name="aTransform">Матрица трансформации первой коробки</param>
        /// <param name="bSize">Размер второй коробки</param>
        /// <param name="bTransform">Матрица трансформации второй коробки</param>
        /// <returns>Точка пересечения или null, если пересечений нет</returns>
        public static FVector2? BoxCollision(FVector2 aSize, FMatrix3x3 aTransform, FVector2 bSize, FMatrix3x3 bTransform)
        {
            var half = aSize * 0.5f;
            var p1 = new FVector2(aTransform * new FVector3(-half.X, -half.Y, 1));
            var p2 = new FVector2(aTransform * new FVector3(-half.X, half.Y, 1));
            var p3 = new FVector2(aTransform * new FVector3(half.X, half.Y, 1));
            var p4 = new FVector2(aTransform * new FVector3(half.X, -half.Y, 1));

            var inverted = bTransform.Inverse;
            var t = Intersection(new FLine2(p1, p2), bSize, inverted);
            if (t != null)
                return FVector2.Lerp(p1, p2, t.Sum() / t.Length);
        
            t = Intersection(new FLine2(p2, p3), bSize, inverted);
            if (t != null)
                return FVector2.Lerp(p2, p3, t.Sum() / t.Length);
        
            t = Intersection(new FLine2(p3, p4), bSize, inverted);
            if (t != null)
                return FVector2.Lerp(p3, p4, t.Sum() / t.Length);

            t = Intersection(new FLine2(p4, p1), bSize, inverted);
            if (t != null)
                return FVector2.Lerp(p4, p1, t.Sum() / t.Length);
        
            return null;
        }
        /// <summary>
        /// Вычисляет пересечение прямоугольных коробок с учётом трансформаций
        /// </summary>
        /// <param name="aSize">Размер первой коробки</param>
        /// <param name="aTransform">Матрица трансформации первой коробки</param>
        /// <param name="bSize">Размер второй коробки</param>
        /// <param name="bTransform">Матрица трансформации второй коробки</param>
        /// <returns>Точка пересечения или null, если пересечений нет</returns>
        public static DVector2? BoxCollision(DVector2 aSize, DMatrix3x3 aTransform, DVector2 bSize, DMatrix3x3 bTransform)
        {
            var half = aSize * 0.5f;
            var p1 = new DVector2(aTransform * new DVector3(-half.X, -half.Y, 1));
            var p2 = new DVector2(aTransform * new DVector3(-half.X, half.Y, 1));
            var p3 = new DVector2(aTransform * new DVector3(half.X, half.Y, 1));
            var p4 = new DVector2(aTransform * new DVector3(half.X, -half.Y, 1));

            var inverted = bTransform.Inverse;
            var t = Intersection(new DLine2(p1, p2), bSize, inverted);
            if (t != null)
                return DVector2.Lerp(p1, p2, t.Sum() / t.Length);
        
            t = Intersection(new DLine2(p2, p3), bSize, inverted);
            if (t != null)
                return DVector2.Lerp(p2, p3, t.Sum() / t.Length);
        
            t = Intersection(new DLine2(p3, p4), bSize, inverted);
            if (t != null)
                return DVector2.Lerp(p3, p4, t.Sum() / t.Length);

            t = Intersection(new DLine2(p4, p1), bSize, inverted);
            if (t != null)
                return DVector2.Lerp(p4, p1, t.Sum() / t.Length);
        
            return null;
        }
        /// <summary>
        /// Вычисляет пересечение прямоугольных коробок с учётом трансформаций
        /// </summary>
        /// <param name="aSize">Размер первой коробки</param>
        /// <param name="aTransform">Матрица трансформации первой коробки</param>
        /// <param name="bSize">Размер второй коробки</param>
        /// <param name="bTransform">Матрица трансформации второй коробки</param>
        /// <returns>Точка пересечения или null, если пересечений нет</returns>
        /// <exception cref="NotImplementedException"></exception>
        public static FVector3? BoxCollision(FVector3 aSize, FMatrix4x4 aTransform, FVector3 bSize, FMatrix4x4 bTransform)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// Вычисляет пересечение прямоугольных коробок с учётом трансформаций
        /// </summary>
        /// <param name="aSize">Размер первой коробки</param>
        /// <param name="aTransform">Матрица трансформации первой коробки</param>
        /// <param name="bSize">Размер второй коробки</param>
        /// <param name="bTransform">Матрица трансформации второй коробки</param>
        /// <returns>Точка пересечения или null, если пересечений нет</returns>
        /// <exception cref="NotImplementedException"></exception>
        public static DVector3? BoxCollision(DVector3 aSize, DMatrix4x4 aTransform, DVector3 bSize, DMatrix4x4 bTransform)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// Вычисляет коэффициент отражения для s-поляризованного света
        /// </summary>
        /// <param name="dir">Направление падающего света</param>
        /// <param name="refraction">Направление преломлённого света</param>
        /// <param name="normal">Нормаль к поверхности</param>
        /// <param name="n1">Показатель преломления первой среды</param>
        /// <param name="n2">Показатель преломления второй среды</param>
        /// <returns>Коэффициент отражения для s-поляризованного света</returns>
        public static float ReflectionCoefficientSPolarized(FVector3 dir, FVector3 refraction, FVector3 normal, float n1, float n2) {
            var dot = FVector3.Dot(normal, normal);
            var cosDir = FVector3.Dot(dir, normal) / dot;
            var cosRef = FVector3.Dot(refraction, normal) / dot;
        
            return (n1 * cosDir - n2 * cosRef) / (n1 * cosDir + n2 * cosRef);
        }
        /// <summary>
        /// Вычисляет коэффициент отражения для s-поляризованного света
        /// </summary>
        /// <param name="dir">Направление падающего света</param>
        /// <param name="refraction">Направление преломлённого света</param>
        /// <param name="normal">Нормаль к поверхности</param>
        /// <param name="n1">Показатель преломления первой среды</param>
        /// <param name="n2">Показатель преломления второй среды</param>
        /// <returns>Коэффициент отражения для s-поляризованного света</returns>
        public static double ReflectionCoefficientSPolarized(DVector3 dir, DVector3 refraction, DVector3 normal, double n1, double n2) {
            var dot = DVector3.Dot(normal, normal);
            var cosDir = DVector3.Dot(dir, normal) / dot;
            var cosRef = DVector3.Dot(refraction, normal) / dot;
        
            return (n1 * cosDir - n2 * cosRef) / (n1 * cosDir + n2 * cosRef);
        }
        /// <summary>
        /// Вычисляет коэффициент отражения для p-поляризованного света
        /// </summary>
        /// <param name="dir">Направление падающего света</param>
        /// <param name="refraction">Направление преломлённого света</param>
        /// <param name="normal">Нормаль к поверхности</param>
        /// <param name="n1">Показатель преломления первой среды</param>
        /// <param name="n2">Показатель преломления второй среды</param>
        /// <returns>Коэффициент отражения для p-поляризованного света</returns>
        public static float ReflectionCoefficientPPolarized(FVector3 dir, FVector3 refraction, FVector3 normal, float n1, float n2) {
            var dot = FVector3.Dot(normal, normal);
            var cosDir = FVector3.Dot(dir, normal) / dot;
            var cosRef = FVector3.Dot(refraction, normal) / dot;

            return (n2 * cosDir - n1 * cosRef) / (n2 * cosDir + n1 * cosRef);
        }
        /// <summary>
        /// Вычисляет коэффициент отражения для p-поляризованного света
        /// </summary>
        /// <param name="dir">Направление падающего света</param>
        /// <param name="refraction">Направление преломлённого света</param>
        /// <param name="normal">Нормаль к поверхности</param>
        /// <param name="n1">Показатель преломления первой среды</param>
        /// <param name="n2">Показатель преломления второй среды</param>
        /// <returns>Коэффициент отражения для p-поляризованного света</returns>
        public static double ReflectionCoefficientPPolarized(DVector3 dir, DVector3 refraction, DVector3 normal, double n1, double n2) {
            var dot = DVector3.Dot(normal, normal);
            var cosDir = DVector3.Dot(dir, normal) / dot;
            var cosRef = DVector3.Dot(refraction, normal) / dot;

            return (n2 * cosDir - n1 * cosRef) / (n2 * cosDir + n1 * cosRef);
        }
        /// <summary>
        /// Вычисляет комбинированный коэффициент отражения для некотормой смеси s- и p-поляризованного света
        /// </summary>
        /// <param name="dir">Направление падающего света</param>
        /// <param name="refraction">Направление преломлённого света</param>
        /// <param name="normal">Нормаль к поверхности</param>
        /// <param name="n1">Показатель преломления первой среды</param>
        /// <param name="n2">Показатель преломления второй среды</param>
        /// <returns>Комбинированный коэффициент отражения</returns>
        public static float ReflectionCoefficientCombined(FVector3 dir, FVector3 refraction, FVector3 normal, float n1, float n2) {
            var dot = FVector3.Dot(normal, normal);
            var cosDir = FVector3.Dot(dir, normal) / dot;
            var cosRef = FVector3.Dot(refraction, normal) / dot;

            var rs = (n1 * cosDir - n2 * cosRef) / (n1 * cosDir + n2 * cosRef);
            var rp = (n2 * cosDir - n1 * cosRef) / (n2 * cosDir + n1 * cosRef);

            return MathF.Sqrt(rs * rs + rp * rp);
        }
        /// <summary>
        /// Вычисляет комбинированный коэффициент отражения для некотормой смеси s- и p-поляризованного света
        /// </summary>
        /// <param name="dir">Направление падающего света</param>
        /// <param name="refraction">Направление преломлённого света</param>
        /// <param name="normal">Нормаль к поверхности</param>
        /// <param name="n1">Показатель преломления первой среды</param>
        /// <param name="n2">Показатель преломления второй среды</param>
        /// <returns>Комбинированный коэффициент отражения</returns>
        public static double ReflectionCoefficientCombined(DVector3 dir, DVector3 refraction, DVector3 normal, double n1, double n2) {
            var dot = DVector3.Dot(normal, normal);
            var cosDir = DVector3.Dot(dir, normal) / dot;
            var cosRef = DVector3.Dot(refraction, normal) / dot;

            var rs = (n1 * cosDir - n2 * cosRef) / (n1 * cosDir + n2 * cosRef);
            var rp = (n2 * cosDir - n1 * cosRef) / (n2 * cosDir + n1 * cosRef);

            return Math.Sqrt(rs * rs + rp * rp);
        }

    }
}