using System.Numerics;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Math.Noises.Linear
{
    /// <summary>
    /// Двумерный шум Перлина
    /// </summary>
    public class PerlinNoise2D : INoise<FVector2, float>
    {
        /// <summary>
        /// Сид для генерации шума
        /// </summary>
        [SerializableField, ShowInInspector] private readonly ulong _seed;

        /// <summary>
        /// Конструктор шума Перлина с указанным сидом
        /// </summary>
        /// <param name="seed">Сид для генерации шума</param>
        public PerlinNoise2D(ulong seed)
        {
            _seed = seed;
        }
        /// <summary>
        /// Генерирует значение шума Перлина для заданной 2D точки
        /// </summary>
        /// <param name="value">2D точка для генерации шума</param>
        /// <returns>Значение шума Перлина в заданной точке</returns>
        public float Generate(FVector2 value)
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
            return p0 + (p1 - p0) * Curve(fx);
        }
        /// <summary>
        /// Кривая сглаживания для интерполяции
        /// </summary>
        /// <param name="t">Параметр интерполяции</param>
        /// <returns>Значение кривой сглаживания в точке t</returns>
        private static float Curve(float t) => t * t * (3 - 2 * t);
    }
}