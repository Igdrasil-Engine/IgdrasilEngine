using System.Numerics;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Math.Noises.Linear
{
    /// <summary>
    /// Градиентный шум Перлина в 2D
    /// </summary>
    public class GradientNoise2D : INoise<FVector2, FVector2>
    {
        /// <summary>
        /// Сид для генерации псевдослучайных градиентов
        /// </summary>
        [SerializableField, ShowInInspector] private readonly ulong _seed;

        /// <summary>
        /// Инициализирует градиентный шум с заданным сидом
        /// </summary>
        /// <param name="seed">Сид для генерации псевдослучайных градиентов</param>
        public GradientNoise2D(ulong seed)
        {
            _seed = seed;
        }
        /// <summary>
        /// Генерирует градиентный шум для заданной точки
        /// </summary>
        /// <param name="value">2D точка для генерации шума</param>
        /// <returns>Вектор градиентного шума в заданной точке</returns>
        public FVector2 Generate(FVector2 value)
        {
            var cx = (int) value.X;
            var cy = (int) value.Y;

            var fx = value.X - cx;
            var fy = value.Y - cy;

            var p00 = new Random(_seed, (ulong) HashCode.Combine(cx, cy)).NextFloat();
            var p10 = new Random(_seed, (ulong) HashCode.Combine(cx + 1, cy)).NextFloat();
            var p01 = new Random(_seed, (ulong) HashCode.Combine(cx, cy + 1)).NextFloat();
            var p11 = new Random(_seed, (ulong) HashCode.Combine(cx + 1, cy + 1)).NextFloat();

            var p0 = p00 + (p01 - p00) * Curve(fy);
            var p1 = p10 + (p11 - p10) * Curve(fy);
            var dx = (p1 - p0) * CurveDer(fx);
        
            p0 = p00 + (p10 - p00) * Curve(fx);
            p1 = p01 + (p11 - p01) * Curve(fx);
            var dy = (p1 - p0) * CurveDer(fy);
        
            return new FVector2(dx, dy);
        }
        /// <summary>
        /// Кривая сглаживания для интерполяции
        /// </summary>
        /// <param name="t">Параметр интерполяции</param>
        /// <returns>Значение кривой сглаживания в точке t</returns>
        private static float Curve(float t) => t * t * (3 - 2 * t);
        /// <summary>
        /// Производная кривой сглаживания для интерполяции
        /// </summary>
        /// <param name="t">Параметр интерполяции</param>
        /// <returns>Значение производной кривой сглаживания в точке t</returns>
        private static float CurveDer(float t) => 6 * t * (1 - t);
    }
}