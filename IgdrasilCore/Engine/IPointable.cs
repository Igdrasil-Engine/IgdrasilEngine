namespace IgdrasilEngine.Engine
{
    /// <summary>
    /// Интерфейс для объектов, которые могут предоставлять указатель на неуправляемый ресурс
    /// </summary>
    /// <typeparam name="T">Тип указателя</typeparam>
    public interface IPointable<T> where T : unmanaged
    {
        /// <summary>
        /// Указатель на неуправляемый ресурс
        /// </summary>
        public T Pointer { get; }
    }
}