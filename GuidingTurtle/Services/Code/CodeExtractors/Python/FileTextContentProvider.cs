using System.Text;
using Microsoft.Scripting;

namespace GuidingTurtle.Services.Code.CodeExtractors.Python
{
    /// <summary>
    /// Поставщик текстового содержимого из файла
    /// </summary>
    public class FileTextContentProvider : TextContentProvider
    {
        private readonly string _filePath;

        /// <summary>
        /// Поставщик текстового содержимого из файла
        /// </summary>
        /// <param name="filePath">Путь к файлу</param>
        public FileTextContentProvider(string filePath)
        {
            _filePath = filePath;
        }

        /// <summary>
        /// Получает ридер для чтения содержимого файла
        /// </summary>
        /// <returns>Ридер для чтения содержимого файла</returns>
        public override SourceCodeReader GetReader() => new(
            new StreamReader(_filePath),
            Encoding.UTF8
        );
    }
}