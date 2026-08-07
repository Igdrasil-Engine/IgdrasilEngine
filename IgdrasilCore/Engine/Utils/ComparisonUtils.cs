namespace IgdrasilEngine.Engine.Utils
{
    /// <summary>
    /// Утилиты для сравнения объектов
    /// </summary>
    public static class ComparisonUtils
    {
        /// <summary>
        /// Сравнивает два словаря на равенство по ключам и значениям
        /// </summary>
        /// <typeparam name="TKey">Тип ключа словаря</typeparam>
        /// <typeparam name="TValue">Тип значения словаря</typeparam>
        /// <param name="dict1">Первый словарь</param>
        /// <param name="dict2">Второй словарь</param>
        /// <returns>True, если словари равны, иначе False</returns>
        public static bool CompareDictionaries<TKey, TValue>(
            Dictionary<TKey, TValue> dict1,
            Dictionary<TKey, TValue> dict2
        ) where TKey : notnull
        {
            if (dict1 == dict2) return true;
            if (dict1 == null || dict2 == null) return false;
            if (dict1.Count != dict2.Count) return false;

            var valueComparer = EqualityComparer<TValue>.Default;

            foreach (var kvp in dict1)
            {
                if (!dict2.TryGetValue(kvp.Key, out var value2)) return false;
                if (!valueComparer.Equals(kvp.Value, value2)) return false;
            }

            return true;
        }
    }
}