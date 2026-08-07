namespace IgdrasilEngine.Engine.Mathematics.Noises
{
    /// <summary>
    /// Интерфейс генерации шума
    /// </summary>
    /// <typeparam name="TIn">Тип входных данных</typeparam>
    /// <typeparam name="TOut">Тип выходных данных</typeparam>
    public interface INoise<in TIn, out TOut> where TIn : struct where TOut : struct 
    {
        public TOut Generate(TIn value);
    }
}