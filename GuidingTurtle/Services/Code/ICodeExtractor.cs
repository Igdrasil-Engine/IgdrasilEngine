using GuidingTurtle.Models.Code;

namespace GuidingTurtle.Services.Code
{
    public interface ICodeExtractor
    {
        /// <summary>
        /// Извлекает все элементы кода из файла или проекта
        /// </summary>
        IEnumerable<CodeItem> ExtractCodeItems();

        /// <summary>
        /// Получает сводку документации для элемента кода
        /// </summary>
        CodeDocumentation? TryGetCodeItemDocumentation(Guid id);

        /// <summary>
        /// Получает сигнатуру элемента кода (например: public class MyClass : BaseClass)
        /// </summary>
        string? GetCodeItemSignature(Guid id);

        /// <summary>
        /// Получает полную декларацию элемента кода включая тело
        /// </summary>
        string? GetCodeItemDeclaration(Guid id);

        /// <summary>
        /// Получает модификаторы доступа элемента (public, private, protected, internal и т.д.)
        /// </summary>
        IEnumerable<string>? GetAccessModifiers(Guid id);

        /// <summary>
        /// Получает базовые типы или интерфейсы, которые реализует элемент
        /// </summary>
        IEnumerable<string>? GetBaseTypes(Guid id);

        /// <summary>
        /// Получает атрибуты применённые к элементу кода
        /// </summary>
        IEnumerable<string>? GetAttributes(Guid id);

        /// <summary>
        /// Получает XML документацию элемента в сыром виде
        /// </summary>
        string? GetRawDocumentation(Guid id);

        string? GetReturnValue(Guid id);

        /// <summary>
        /// Получает вложенные элементы (например, методы класса)
        /// </summary>
        IEnumerable<CodeItem>? GetNestedItems(Guid id);

        /// <summary>
        /// Получает расположение элемента в исходном файле
        /// </summary>
        CodeLocation? GetCodeLocation(Guid id);

        /// <summary>
        /// Получает путь к файлу, который обрабатывает экстрактор
        /// </summary>
        string? FilePath { get; }
        string Language { get; }
    }
}