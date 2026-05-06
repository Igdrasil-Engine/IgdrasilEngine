using System.Text;

namespace IgdrasilEngine.Engine.Exceptions
{
    /// <summary>
    /// Исключение, обозначающее ошибку существование которой вызывает недоумение и ступор (WTF - What The Fuck)
    /// </summary>
    public class WhatTheFuckException : IgdrasilException
    {
        /// <summary>
        /// Данные, связанные с исключением WTF
        /// </summary>
        private readonly string _wtfData;

        /// <summary>
        /// Инициализирует исключение WTF с указанными данными
        /// </summary>
        /// <param name="wtfData">Данные, связанные с исключением WTF</param>
        public WhatTheFuckException(string wtfData) => _wtfData = wtfData;
        /// <summary>
        /// Инициализирует исключение WTF с указанными данными и сообщением
        /// </summary>
        /// <param name="wtfData">Данные, связанные с исключением WTF</param>
        /// <param name="message">Сообщение об ошибке</param>
        public WhatTheFuckException(string wtfData, string? message) : base(message) => _wtfData = wtfData;
        /// <summary>
        /// Инициализирует исключение WTF с указанными данными, сообщением и внутренним исключением
        /// </summary>
        /// <param name="wtfData">Данные, связанные с исключением WTF</param>
        /// <param name="message">Сообщение об ошибке</param>
        /// <param name="innerException">Внутреннее исключение</param>
        public WhatTheFuckException(string wtfData, string? message, Exception? innerException) : base(message, innerException) => _wtfData = wtfData;
        /// <summary>
        /// Записывает дополнительные данные об исключении WTF в сообщение об ошибке
        /// </summary>
        /// <param name="builder">StringBuilder сообщения об ошибке</param>
        public override void WriteAdditionalData(StringBuilder builder) =>
            builder.AppendLine("## WTF: " + _wtfData);
        /// <summary>
        /// Дополнительные теги для классификации исключения
        /// </summary>
        public override string[] AdditionalTags => [ExceptionTags.WTF];
    }
}