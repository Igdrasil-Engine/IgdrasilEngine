using System.Text.RegularExpressions;

namespace IgdrasilEngine.Engine.Utils
{
    /// <summary>
    /// Утилиты для работы со строками
    /// </summary>
    public static partial class StringUtils
    {
        /// <summary>
        /// Форматирует строку, заменяя плейсхолдеры вида {key} на соответствующие значения из словаря
        /// </summary>
        /// <param name="format">Исходная строка с плейсхолдерами</param>
        /// <param name="values">Словарь значений для замены плейсхолдеров</param>
        /// <param name="comparisonType">Тип сравнения строк для поиска плейсхолдеров</param>
        /// <returns>Отформатированная строка</returns>
        public static string Format(this string format, IDictionary<string, string> values, StringComparison comparisonType = StringComparison.Ordinal)
        {
            return values.Aggregate(format, (current, p) => 
                current.Replace("{" + p.Key + "}", p.Value, comparisonType));
        }
        /// <summary>
        /// Разбивает CamelCase строку на отдельные слова с заданным разделителем
        /// </summary>
        /// <param name="value">Исходная строка в формате CamelCase</param>
        /// <param name="uppercase">Флаг, указывающий, нужно ли приводить первые буквы слов к верхнему регистру</param>
        /// <param name="separator">Разделитель для слов</param>
        /// <returns>Строка с разделёнными словами</returns>
        public static string SplitCamelCase(this string value, bool uppercase = true, string separator = " ")
        {
            var words = CamelCaseRegex().Matches(value).OfType<Match>()
                .Select(m =>
                {
                    var value = m.Value;
                    if (value.StartsWith('_')) value = value[1..];
                    else if (value.StartsWith("m_")) value = value[2..];
                
                    if (char.IsUpper(value[0]) ^ uppercase)
                    {
                        if (uppercase)
                            return char.ToUpper(value[0]) + value[1..];
                        return char.ToLower(value[0]) + value[1..];
                    }
                    return value;
                })
                .ToArray();
            return string.Join(separator, words);
        }
    
        /// <summary>
        /// Вычисляет индекс первой позиции, в которой две строки отличаются
        /// </summary>
        /// <param name="str">Первая строка для сравнения</param>
        /// <param name="other">Вторая строка для сравнения</param>
        /// <returns>Индекс первой различающейся позиции или -1, если строки идентичны</returns>
        public static int ComputeFirstDifferenceIndex(this string str, string other)
        {
            ArgumentNullException.ThrowIfNull(str);
            ArgumentNullException.ThrowIfNull(other);

            var minLength = Math.Min(str.Length, other.Length);
            for (var i = 0; i < minLength; i++)
                if (str[i] != other[i]) 
                    return i;
            return str.Length == other.Length ? -1 : minLength;
        }
    
        [GeneratedRegex("([A-Z]+(?![a-z])|[A-Z][a-z]+|[0-9]+|[a-z]+)")]
        private static partial Regex CamelCaseRegex();
    }
}