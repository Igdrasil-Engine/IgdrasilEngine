namespace IgdrasilEngine.Engine.Mathematics.Transforms
{
    /// <summary>
    /// Дискретное преобразование Хартли
    /// </summary>
    public class DiscreteHartleyTransform : ITransform<float[], float[]>
    {
        /// <summary>
        /// Квадратный корень из 2 (константа используемая в вычислениях)
        /// </summary>
        private static readonly float Sqrt2 = MathF.Sqrt(2);
        /// <summary>
        /// Четверть числа Пи (константа используемая в вычислениях)
        /// </summary>
        private const float Pi4 = 0.25f * MathF.PI;

        /// <summary>
        /// Преобразование входного массива данных с помощью дискретного преобразования Хартли
        /// </summary>
        /// <param name="input">Входной массив данных</param>
        /// <returns>Преобразованный массив данных</returns>
        public float[] Transform(float[] input)
        {
            var output = new float[input.Length];
            for (var i = 0; i < input.Length; i++)
                output[i] = Hartley(i, input) / input.Length;
            return output;
        }

        /// <summary>
        /// Обратное преобразование массива данных с помощью дискретного преобразования Хартли
        /// </summary>
        /// <param name="input">Преобразованный массив данных</param>
        /// <returns>Восстановленный исходный массив данных</returns>
        public float[] Inverse(float[] input)
        {
            var output = new float[input.Length];
            for (var i = 0; i < input.Length; i++)
                output[i] = Hartley(i, input);
            return output;
        }
    
        /// <summary>
        /// Вычисляет значение преобразования Хартли для заданной частоты и данных
        /// </summary>
        /// <param name="frequency">Частота для вычисления преобразования</param>
        /// <param name="data">Входные данные для преобразования</param>
        /// <returns>Вычисленное значение преобразования Хартли</returns>
        private static float Hartley(float frequency, float[] data)
        {
            var factor = MathF.Tau * frequency / data.Length;
            var output = 0f;
            for (var i = 0; i < data.Length; i++)
            {
                var pos = i * factor;
                output += data[i] * MathF.Sin(pos + Pi4);
            }
            return Sqrt2 * output;
        }
    }
}