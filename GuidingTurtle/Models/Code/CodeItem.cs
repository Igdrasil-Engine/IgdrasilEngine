using GuidingTurtle.Services.Code;

namespace GuidingTurtle.Models.Code
{
    /// <summary>
    /// Представляет элемент кода (класс, метод, свойство и т.д.)
    /// </summary>
    public class CodeItem
    {
        /// <summary>
        /// Стабильный идентификатор элемента (детерминированный GUID)
        /// </summary>
        public required Guid Id { get; set; }
        /// <summary>
        /// Имя элемента кода
        /// </summary>
        public required string Name { get; set; }
    
        /// <summary>
        /// Тип элемента (класс, метод, свойство и т.д.)
        /// </summary>
        public required CodeItemType Type { get; set; }
        /// <summary>
        /// Namespace, к которому принадлежит элемент
        /// </summary>
        public required string Namespace { get; set; }
        /// <summary>
        /// Сигнатура элемента (например, для метода)
        /// </summary>
        public string? Signature { get; set; }
        /// <summary>
        /// Модификаторы доступа (public, private, protected и т.д.)
        /// </summary>
        public IEnumerable<string> AccessModifiers { get; set; } = [];
        /// <summary>
        /// Базовые типы или интерфейсы
        /// </summary>
        public IEnumerable<string> BaseTypes { get; set; } = [];
        /// <summary>
        /// Местоположение элемента в исходном коде
        /// </summary>
        public CodeLocation? Location { get; set; }
        /// <summary>
        /// Экстрактор для вложенных элементов (например, методы внутри класса)
        /// </summary>
        public ICodeExtractor? NestedExtractor { get; set; }
    }
}