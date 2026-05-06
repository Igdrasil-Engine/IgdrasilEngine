namespace IgdrasilEngine.Engine.Attributes
{
    /// <summary>
    /// Атрибут для явного экспорта методов и свойств в скриптинговый движок
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Class, AllowMultiple = false)]
    public class ScriptExposedAttribute : Attribute
    {
        /// <summary>
        /// Имя, под которым экспортируется элемент в скрипты
        /// </summary>
        public string? ExportName { get; set; }
    
        /// <summary>
        /// Описание элемента для документации
        /// </summary>
        public string? Description { get; set; }
    
        /// <summary>
        /// Указывает, доступен ли элемент только для чтения в скриптах
        /// </summary>
        public bool ReadOnly { get; set; }
    
        /// <summary>
        /// Версия, начиная с которой элемент доступен
        /// </summary>
        public string? AvailableSince { get; set; }
    
        /// <summary>
        /// Версия, начиная с которой элемент устарел
        /// </summary>
        public string? DeprecatedSince { get; set; }
    
        /// <summary>
        /// Рекомендация на замену устаревшего элемента
        /// </summary>
        public string? ReplaceWith { get; set; }

        /// <summary>
        /// Создает новый атрибут экспорта в скрипты
        /// </summary>
        /// <param name="exportName">Имя экспорта (если null, используется исходное имя)</param>
        public ScriptExposedAttribute(string? exportName = null)
        {
            ExportName = exportName;
        }
    }

    /// <summary>
    /// Атрибут для регистрации перечислений в скриптинговом движке
    /// </summary>
    [AttributeUsage(AttributeTargets.Enum, AllowMultiple = false)]
    public class ScriptExposedEnumAttribute : ScriptExposedAttribute
    {
        /// <summary>
        /// Указывает, должны ли значения перечисления быть доступны как константы
        /// </summary>
        public bool ExposeValues { get; set; } = true;

        /// <summary>
        /// Создает новый атрибут для экспорта перечисления
        /// </summary>
        /// <param name="exportName">Имя экспорта</param>
        public ScriptExposedEnumAttribute(string? exportName = null) : base(exportName)
        {
        }
    }
}
