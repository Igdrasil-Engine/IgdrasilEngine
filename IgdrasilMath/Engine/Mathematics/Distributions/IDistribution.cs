using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Mathematics.Distributions
{
    /// <summary>
    /// Интерфейс для математических распределений
    /// </summary>
    public interface IDistribution
    {
        /// <summary>
        /// Вычисляет значение распределения в точке x
        /// </summary>
        /// <param name="x">Точка, в которой вычисляется значение распределения</param>
        /// <returns>Значение распределения в точке x</returns>
        public float Compute(float x);
        /// <summary>
        /// Генерирует случайное значение на основе распределения
        /// </summary>
        /// <param name="random">Генератор случайных чисел</param>
        /// <returns>Случайное значение, сгенерированное на основе распределения</returns>
        public float RandomValue(Random random);
    }
}