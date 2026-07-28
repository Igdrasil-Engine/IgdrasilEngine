using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Mathematics.Distributions
{
    /// <summary>
    /// Экспоненциальное распределение
    /// </summary>
    public class ExponentialDistribution : IDistribution
    {
        /// <summary>
        /// Параметр распределения альфа (скорость распада)
        /// </summary>
        [SerializableField, ShowInInspector] private float Alpha { get; }
        /// <summary>
        /// Создает новое экспоненциальное распределение с заданным параметром альфа
        /// </summary>
        /// <param name="alpha">Параметр распределения альфа (скорость распада)</param>
        public ExponentialDistribution(float alpha) => Alpha = alpha;
        /// <summary>
        /// Вычисляет значение функции плотности вероятности в точке x
        /// </summary>
        /// <param name="x">Точка, в которой вычисляется значение функции плотности вероятности</param>
        /// <returns>Значение функции плотности вероятности в точке x</returns>
        public float Compute(float x) => Alpha * MathF.Exp(-Alpha * x);
        /// <summary>
        /// Генерирует случайное значение на основе экспоненциального распределения
        /// </summary>
        /// <param name="random">Генератор случайных чисел</param>
        /// <returns>Случайное значение, сгенерированное на основе экспоненциального распределения</returns>
        public float RandomValue(Random random) => -MathF.Log(1 - random.NextFloat()) / Alpha;
    }
}