using System.Numerics;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Math.Noises.Linear
{
    /// <summary>
    /// Трехмерный шум Перлина
    /// </summary>
    public class LinearNoise3D : INoise<FVector3, float>
    {
        /// <summary>
        /// Сид для генерации шума
        /// </summary>
        [SerializableField, ShowInInspector] private readonly ulong _seed;
        /// <summary>
        /// Конструктор шума Перлина с указанным сидом
        /// </summary>
        /// <param name="seed">Сид для генерации шума</param>
        public LinearNoise3D(ulong seed)
        {
            _seed = seed;
        }
        /// <summary>
        /// Генерирует значение шума Перлина для заданной 3D точки
        /// </summary>
        /// <param name="value">3D точка для генерации шума</param>
        /// <returns>Значение шума Перлина в заданной точке</returns>
        public float Generate(FVector3 value)
        {
            var cx = (int) value.X;
            var cy = (int) value.Y;
            var cz = (int) value.Z;

            var fx = value.X - cx;
            var fy = value.Y - cy;
            var fz = value.Z - cz;

            var p000 = new Random(_seed, (ulong) HashCode.Combine(cx, cy, cz)).NextFloat();
            var p100 = new Random(_seed, (ulong) HashCode.Combine(cx + 1, cy, cz)).NextFloat();
            var p010 = new Random(_seed, (ulong) HashCode.Combine(cx, cy + 1, cz)).NextFloat();
            var p110 = new Random(_seed, (ulong) HashCode.Combine(cx + 1, cy + 1, cz)).NextFloat();
            var p001 = new Random(_seed, (ulong) HashCode.Combine(cx, cy, cz + 1)).NextFloat();
            var p101 = new Random(_seed, (ulong) HashCode.Combine(cx + 1, cy, cz + 1)).NextFloat();
            var p011 = new Random(_seed, (ulong) HashCode.Combine(cx, cy + 1, cz + 1)).NextFloat();
            var p111 = new Random(_seed, (ulong) HashCode.Combine(cx + 1, cy + 1, cz + 1)).NextFloat();

            var p00 = p000 + (p001 - p000) * Curve(fz);
            var p10 = p100 + (p101 - p100) * Curve(fz);
            var p01 = p010 + (p011 - p010) * Curve(fz);
            var p11 = p110 + (p111 - p110) * Curve(fz);
        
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