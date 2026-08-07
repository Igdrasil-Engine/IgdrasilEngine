using System.Text;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;

namespace IgdrasilEngine.Engine.Exceptions
{
    /// <summary>
    /// Исключение, связанное с ошибками при работе с AssetBundle
    /// </summary>
    public class AssetBundleException : IgdrasilException
    {
        /// <summary>
        /// Сериализатор AssetBundle для включения данных бандла в сообщение об ошибке
        /// </summary>
        private static readonly AssetBundleXmlSerializer Serializer = new();
        /// <summary>
        /// AssetBundle, связанный с исключением
        /// </summary>
        private readonly AssetBundle _bundle;
        /// <summary>
        /// Инициализирует исключение для указанного AssetBundle
        /// </summary>
        /// <param name="bundle">AssetBundle, связанный с исключением</param>
        public AssetBundleException(AssetBundle bundle) => _bundle = bundle;
        /// <summary>
        /// Инициализирует исключение для указанного AssetBundle с сообщением об ошибке
        /// </summary>
        /// <param name="bundle">AssetBundle, связанный с исключением</param>
        /// <param name="message">Сообщение об ошибке</param>
        public AssetBundleException(AssetBundle bundle, string? message) : base(message) => _bundle = bundle;
        /// <summary>
        /// Инициализирует исключение для указанного AssetBundle с сообщением об ошибке и внутренним исключением
        /// </summary>
        /// <param name="bundle">AssetBundle, связанный с исключением</param>
        /// <param name="message">Сообщение об ошибке</param>
        /// <param name="innerException">Внутреннее исключение</param>
        public AssetBundleException(AssetBundle bundle, string? message, Exception? innerException) : base(message, innerException) => _bundle = bundle;
        /// <summary>
        /// Записывает дополнительные данные об AssetBundle в сообщение об ошибке
        /// </summary>
        /// <param name="builder">StringBuilder сообщения об ошибке</param>
        public override void WriteAdditionalData(StringBuilder builder)
        {
            builder.AppendLine("## Asset Bundle:");
            builder.AppendLine("```");
            builder.AppendLine(Encoding.UTF8.GetString(Serializer.Serialize(_bundle)));
            builder.AppendLine("```");
        }
        /// <summary>
        /// Дополнительные теги для классификации исключения
        /// </summary>
        public override string[] AdditionalTags => [ExceptionTags.IO, ExceptionTags.AssetBundle];
    }
}