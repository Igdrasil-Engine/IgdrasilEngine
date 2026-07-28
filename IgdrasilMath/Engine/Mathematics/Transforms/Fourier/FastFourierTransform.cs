using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Mathematics.Transforms.Fourier
{
    /// <summary>
    /// Быстрое преобразование Фурье (FFT) для комплексных чисел произвольной размерности массива.
    /// </summary>
    public class FastFourierTransform : ITransform<FVector2[], FVector2[]>
    {
        /// <summary>
        /// Прямое преобразование Фурье
        /// </summary>
        /// <param name="input">Входной массив комплексных чисел</param>
        /// <returns>Массив комплексных чисел после преобразования</returns>
        public FVector2[] Transform(FVector2[] input)
        {
            var batchCount = Decompose(input.Length);
            if (batchCount == 1 || input.Length <= 16)
            {
                var output = new FVector2[input.Length];
                for (var i = 0; i < input.Length; i++)
                    output[i] = FwdFreq(i, input);
                return output;
            }
            else
            {
                var size = input.Length / batchCount;
                var factor = MathF.Tau / input.Length;

                var batches = new FVector2[batchCount][];
                for (var i = 0; i < batchCount; i++)
                {
                    batches[i] = Transform(input.Where((_, j) => j % batchCount == i).ToArray());
                    for (var j = 0; j < size; j++)
                    {
                        var pos = factor * i * j;
                        var vec = new FVector2(MathF.Cos(pos), -MathF.Sin(pos));
                        batches[i][j] = new FVector2(
                            batches[i][j].X * vec.X - batches[i][j].Y * vec.Y,
                            batches[i][j].X * vec.Y + batches[i][j].Y * vec.X
                        );
                    }
                }

                var output = new FVector2[input.Length];
                for (var k = 0; k < size; k++)
                for (var i = 0; i < batchCount; i++)
                {
                    var pos = k + size * i;
                    output[pos] = FVector2.Zero;

                    var localFactor = factor * size * i;
                    for (var j = 0; j < batchCount; j++)
                    {
                        var x = localFactor * j;
                        var vec = new FVector2(MathF.Cos(x), -MathF.Sin(x));
                        output[pos] += new FVector2(
                            batches[j][k].X * vec.X - batches[j][k].Y * vec.Y,
                            batches[j][k].X * vec.Y + batches[j][k].Y * vec.X
                        );
                    }
                    output[pos] /= batchCount;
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
            var batchCount = Decompose(input.Length);
            if (batchCount == 1 || input.Length <= 16)
            {
                var output = new FVector2[input.Length];
                for (var i = 0; i < input.Length; i++)
                    output[i] = BwdFreq(i, input);
                return output;
            }
            else
            {
                var size = input.Length / batchCount;
                var factor = MathF.Tau / input.Length;

                var batches = new FVector2[batchCount][];
                for (var i = 0; i < batchCount; i++)
                {
                    batches[i] = Inverse(input.Where((_, j) => j % batchCount == i).ToArray());
                    for (var j = 0; j < size; j++)
                    {
                        var pos = factor * i * j;
                        var vec = new FVector2(MathF.Cos(pos), MathF.Sin(pos));
                        batches[i][j] = new FVector2(
                            batches[i][j].X * vec.X - batches[i][j].Y * vec.Y,
                            batches[i][j].X * vec.Y + batches[i][j].Y * vec.X
                        );
                    }
                }

                var output = new FVector2[input.Length];
                for (var k = 0; k < size; k++)
                for (var i = 0; i < batchCount; i++)
                {
                    var pos = k + size * i;
                    output[pos] = FVector2.Zero;

                    var localFactor = factor * size * i;
                    for (var j = 0; j < batchCount; j++)
                    {
                        var x = localFactor * j;
                        var vec = new FVector2(MathF.Cos(x), MathF.Sin(x));
                        output[pos] += new FVector2(
                            batches[j][k].X * vec.X - batches[j][k].Y * vec.Y,
                            batches[j][k].X * vec.Y + batches[j][k].Y * vec.X
                        );
                    }
                }

                return output;
            }
        }
        /// <summary>
        /// Разлагает число на два множителя для использования в алгоритме FFT
        /// </summary>
        /// <param name="num">Число для разложения</param>
        /// <returns>Множитель числа</returns>
        private static int Decompose(int num)
        {
            var val = (int) MathF.Sqrt(num);
            while (num % val != 0) val--;
            return val;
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