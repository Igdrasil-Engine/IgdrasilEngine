namespace GuidingTurtle.Models.Code
{
    /// <summary>
    /// Типы элементов кода
    /// </summary>
    public enum CodeItemType
    {
        /// <summary>
        /// Класс
        /// </summary>
        Class,
        /// <summary>
        /// Структура
        /// </summary>
        Struct,
        /// <summary>
        /// Интерфейс
        /// </summary>
        Interface,
        /// <summary>
        /// Перечисление
        /// </summary>
        Enum,
        /// <summary>
        /// Элемент перечисления
        /// </summary>
        EnumMember,
        /// <summary>
        /// Метод
        /// </summary>
        Method,
        /// <summary>
        /// Свойство
        /// </summary>
        Property,
        /// <summary>
        /// Поле
        /// </summary>
        Field,
        /// <summary>
        /// Событие
        /// </summary>
        Event,
        /// <summary>
        /// Конструктор
        /// </summary>
        Constructor,
        /// <summary>
        /// Деструктор
        /// </summary>
        Destructor,
        /// <summary>
        /// Оператор
        /// </summary>
        Operator,
        /// <summary>
        /// Неизвестный тип
        /// </summary>
        Unknown
    }
}