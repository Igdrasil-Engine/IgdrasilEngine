using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Mathematics.Transforms.Fourier
{
    /// <summary>
    /// Быстрое преобразование Фурье (FFT) для комплексных чисел размерности массива степени двойки.
    /// </summary>
    public class FastFourierTransformRadix2 : ITransform<FVector2[], FVector2[]>
    {
        /// <summary>
        /// Прямое преобразование Фурье
        /// </summary>
        /// <param name="input">Входной массив комплексных чисел</param>
        /// <returns>Массив комплексных чисел после преобразования</returns>
        public FVector2[] Transform(FVector2[] input)
        {
            if (input.Length % 2 != 0 || input.Length <= 16)
            {
                var output = new FVector2[input.Length];
                for (var i = 0; i < input.Length; i++)
                    output[i] = FwdFreq(i, input);
                return output;
            }
            else
            {
                var e = Transform(input.Where((_, i) => i % 2 == 0).ToArray());
                var o = Transform(input.Where((_, i) => i % 2 == 1).ToArray());
                var half = input.Length >>> 1;
                var factor = MathF.Tau / input.Length;

                var output = new FVector2[input.Length];
                for (var i = 0; i < half; i++)
                {
                    var pos = factor * i;
                    var vec = new FVector2(MathF.Cos(pos), -MathF.Sin(pos));
                    var to = new FVector2(
                        o[i].X * vec.X - o[i].Y * vec.Y,
                        o[i].X * vec.Y + o[i].Y * vec.X
                    );
                    output[i] = (e[i] + to) / 2;
                    output[i + half] = (e[i] - to) / 2;
                }

                return output;
            }
        }

        /// <summary>
        /// Обратное преобразование Фурье
        /// </summary>
        /// <param name="input">Входной массив комплексных чисел</param>
        /// <returns>Массив комплексных чисел после обратного преобразования</returns>
        public FVector2[] Inverse(FVector2[] input)
        {
            if (input.Length % 2 != 0 || input.Length <= 16)
            {
                var output = new FVector2[input.Length];
                for (var i = 0; i < input.Length; i++)
                    output[i] = BwdFreq(i, input);
                return output;
            }
            else
            {
                var e = Inverse(input.Where((_, i) => i % 2 == 0).ToArray());
                var o = Inverse(input.Where((_, i) => i % 2 == 1).ToArray());
                var half = input.Length >>> 1;
                var factor = MathF.Tau / input.Length;

                var output = new FVector2[input.Length];
                for (var i = 0; i < half; i++)
                {
                    var x = factor * i;
                    var vec = new FVector2(MathF.Cos(x), MathF.Sin(x));
                    var to = new FVector2(
                        o[i].X * vec.X - o[i].Y * vec.Y,
                        o[i].X * vec.Y + o[i].Y * vec.X
                    );
                    output[i] = e[i] + to;
                    output[i + half] = e[i] - to;
                }
                return output;
            }
        }
    

        /// <summary>
        /// Вычисляет прямую частотную компоненту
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
        /// Вычисляет обратную частотную компоненту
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
                var x = i * factor;
                var vec = new FVector2(MathF.Cos(x), MathF.Sin(x));
                output += new FVector2(
                    data[i].X * vec.X - data[i].Y * vec.Y,
                    data[i].X * vec.Y + data[i].Y * vec.X
                );
            }
            return output;
        }
    }
}