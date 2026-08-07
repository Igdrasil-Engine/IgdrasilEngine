using System.Runtime.Serialization;
using System.Text;

namespace IgdrasilEngine.Engine.Exceptions
{
    /// <summary>
    /// Базовое исключение для всех исключений Igdrasil Engine
    /// </summary>
    public class IgdrasilException : Exception
    {
        /// <summary>
        /// Инициализирует новое исключение IgdrasilException
        /// </summary>
        protected IgdrasilException(){}

        /// <summary>
        /// Инициализирует новое исключение IgdrasilException с сериализацией
        /// </summary>
        /// <param name="info">Информация для сериализации</param>
        /// <param name="context">Контекст сериализации</param>
        [Obsolete("Obsolete")]
        protected IgdrasilException(SerializationInfo info, StreamingContext context) : base(info, context) {}
        /// <summary>
        /// Инициализирует новое исключение IgdrasilException с сообщением
        /// </summary>
        /// <param name="message">Сообщение исключения</param>
        protected IgdrasilException(string? message) : base(message) {}
        /// <summary>
        /// Инициализирует новое исключение IgdrasilException с сообщением и внутренним исключением
        /// </summary>
        /// <param name="message">Сообщение исключения</param>
        /// <param name="innerException">Внутреннее исключение</param>
        protected IgdrasilException(string? message, Exception? innerException) : base(message, innerException){}
        /// <summary>
        /// Записывает дополнительные данные в сообщение об ошибке
        /// </summary>
        /// <param name="builder">StringBuilder сообщения об ошибке</param>
        public virtual void WriteAdditionalData(StringBuilder builder) { }
        /// <summary>
        /// Дополнительные теги для классификации исключения
        /// </summary>
        public virtual string[] AdditionalTags => [];
    }
}