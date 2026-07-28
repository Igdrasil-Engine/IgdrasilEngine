namespace IgdrasilEngine.Engine.Mathematics.Transforms
{
    /// <summary>
    /// Интерфейс преобразования данных
    /// </summary>
    /// <typeparam name="TInput">Тип входных данных</typeparam>
    /// <typeparam name="TOutput">Тип выходных данных</typeparam>
    public interface ITransform<TInput, TOutput>
    {
        /// <summary>
        /// Преобразование входных данных в выходные данные
        /// </summary>
        /// <param name="input">Входные данные</param>
        /// <returns>Преобразованные выходные данные</returns>
        public TOutput Transform(TInput input);
        /// <summary>
        /// Обратное преобразование выходных данных во входные данные
        /// </summary>
        /// <param name="input">Выходные данные</param>
        /// <returns>Входные данные</returns>
        public TInput Inverse(TOutput input);
    }
}