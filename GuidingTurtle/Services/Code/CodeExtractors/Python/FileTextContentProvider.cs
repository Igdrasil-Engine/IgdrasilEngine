using System.Text;
using Microsoft.Scripting;

namespace GuidingTurtle.Services.Code.CodeExtractors.Python;

/// <summary>
/// Поставщик текстового содержимого из файла
/// </summary>
/// <param name="filePath">Путь к файлу</param>
public class FileTextContentProvider(string filePath) : TextContentProvider
{

    /// <summary>
    /// Получает ридер для чтения содержимого файла
    /// </summary>
    /// <returns>Ридер для чтения содержимого файла</returns>
    public override SourceCodeReader GetReader() => new(
            new StreamReader(filePath),
            Encoding.UTF8
        );
}