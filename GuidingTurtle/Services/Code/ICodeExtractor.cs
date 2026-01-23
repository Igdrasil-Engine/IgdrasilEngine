using GuidingTurtle.Models.Code;

namespace GuidingTurtle.Services.Code;

public interface ICodeExtractor
{
    /// <summary>
    /// Извлекает все элементы кода из файла или проекта
    /// </summary>
    IEnumerable<CodeItem> ExtractCodeItems();

    /// <summary>
    /// Получает сводку документации для элемента кода
    /// </summary>
    Summary? TryGetCodeItemSummary(string codeItemName);

    /// <summary>
    /// Получает сигнатуру элемента кода (например: public class MyClass : BaseClass)
    /// </summary>
    string GetCodeItemSignature(string codeItemName);

    /// <summary>
    /// Получает полную декларацию элемента кода включая тело
    /// </summary>
    string GetCodeItemDeclaration(string codeItemName);

    /// <summary>
    /// Получает модификаторы доступа элемента (public, private, protected, internal и т.д.)
    /// </summary>
    IEnumerable<string> GetAccessModifiers(string codeItemName);

    /// <summary>
    /// Получает базовые типы или интерфейсы, которые реализует элемент
    /// </summary>
    IEnumerable<string> GetBaseTypes(string codeItemName);

    /// <summary>
    /// Получает атрибуты применённые к элементу кода
    /// </summary>
    IEnumerable<string> GetAttributes(string codeItemName);

    /// <summary>
    /// Получает XML документацию элемента в сыром виде
    /// </summary>
    string? GetRawDocumentation(string codeItemName);

    /// <summary>
    /// Получает вложенные элементы (например, методы класса)
    /// </summary>
    IEnumerable<CodeItem> GetNestedItems(string codeItemName);

    /// <summary>
    /// Получает расположение элемента в исходном файле
    /// </summary>
    CodeLocation? GetCodeLocation(string codeItemName);

    /// <summary>
    /// Получает путь к файлу, который обрабатывает экстрактор
    /// </summary>
    string? FilePath { get; }
}