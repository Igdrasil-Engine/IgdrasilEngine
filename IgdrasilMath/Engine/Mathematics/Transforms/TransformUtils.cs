namespace IgdrasilEngine.Engine.Mathematics.Transforms
{
    /// <summary>
    /// Утилиты для преобразований
    /// </summary>
    public static class TransformUtils
    {
        /// <summary>
        /// Вычисляет время сигнала по размеру массива и частоте дискретизации
        /// </summary>
        /// <param name="arraySize">Размер массива</param>
        /// <param name="sampleRate">Частота дискретизации</param>
        /// <returns>Время сигнала</returns>
        public static float TimeFromSampleRate(int arraySize, int sampleRate) => (float) arraySize / sampleRate;
        /// <summary>
        /// Вычисляет частоту преобразования по индексу и времени
        /// </summary>
        /// <param name="index">Индекс</param>
        /// <param name="time">Время</param>
        /// <returns>Частота преобразования</returns>
        public static float TransformFrequencyFromIndex(int index, float time) => index / time;
    }
}