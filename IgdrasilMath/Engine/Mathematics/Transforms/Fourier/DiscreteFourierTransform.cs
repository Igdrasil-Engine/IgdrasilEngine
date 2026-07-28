using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Mathematics.Transforms.Fourier
{
    /// <summary>
    /// Дискретное преобразование Фурье (ДПФ) для комплексных чисел
    /// </summary>
    public class DiscreteFourierTransform : ITransform<FVector2[], FVector2[]>
    {
        /// <summary>
        /// Прямое дискретное преобразование Фурье
        /// </summary>
        /// <param name="input">Входной массив комплексных чисел</param>
        /// <returns>Массив комплексных чисел после преобразования</returns>
        public FVector2[] Transform(FVector2[] input)
        {
            var output = new FVector2[input.Length];
            for (var i = 0; i < input.Length; i++)
                output[i] = FwdFreq(i, input);
            return output;
        }
        /// <summary>
        /// Обратное дискретное преобразование Фурье
        /// </summary>
        /// <param name="input">Входной массив комплексных чисел</param>
        /// <returns>Массив комплексных чисел после обратного преобразования</returns>
        public FVector2[] Inverse(FVector2[] input)
        {
            var output = new FVector2[input.Length];
            for (var i = 0; i < input.Length; i++)
                output[i] = BwdFreq(i, input);
            return output;
        }
    

        /// <summary>
        /// Вычисляет прямую частотную компоненту для заданной частоты
        /// </summary>
        /// <param name="frequency">Частота для вычисления компоненты</param>
        /// <param name="data">Входные данные (массив комплексных чисел)</param>
        /// <returns>Вычисленная частотная компонента</returns>
        private static FVector2 FwdFreq(float frequency, FVector2[] data)
        {
            var factor = MathF.Tau * frequency / data.Length;
            var output = FVector2.Zero;
            for (var i = 0; i < data.Length; i++)
            {
                var pos = i * factor;
                var vec = new FVector2(MathF.Cos(pos), -MathF.Sin(pos));
                output += new FVector2(
                    data[i].X * vec.X - data[i].Y * vec.Y,
                    data[i].X * vec.Y + data[i].Y * vec.X
                );
            }
            return output / data.Length;
        }
        /// <summary>
        /// Вычисляет обратную частотную компоненту для заданной частоты
        /// </summary>
        /// <param name="frequency">Частота для вычисления компоненты</param>
        /// <param name="data">Входные данные (массив комплексных чисел)</param>
        /// <returns>Вычисленная частотная компонента</returns>
        private static FVector2 BwdFreq(float frequency, FVector2[] data)
        {
            var factor = MathF.Tau * frequency / data.Length;
            var output = FVector2.Zero;
            for (var i = 0; i < data.Length; i++)
            {
                var pos = i * factor;
                var vec = new FVector2(MathF.Cos(pos), MathF.Sin(pos));
                output += new FVector2(
                    data[i].X * vec.X - data[i].Y * vec.Y,
                    data[i].X * vec.Y + data[i].Y * vec.X
                );
            }
            return output;
        }
    }
}