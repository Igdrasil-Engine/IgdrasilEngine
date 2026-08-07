namespace SapphireCodegen.Utils
{
    /// <summary>
    /// Утилита для глубокого слияния словарей и коллекций параметров
    /// Используется для объединения параметров из разных уровней конфигурации
    /// </summary>
    public static class Merger
    {
        /// <summary>
        /// Рекурсивно объединяет два словаря, копируя значения из src в dst
        /// При совпадении ключей производится глубокое слияние для словарей и коллекций
        /// </summary>
        /// <param name="src">Исходный словарь (приоритет ниже)</param>
        /// <param name="dst">Целевой словарь (приоритет выше, изменяется in-place)</param>
        public static void MergeDictionary(
            IReadOnlyDictionary<string, object> src, 
            IDictionary<string, object> dst
        )
        {
            foreach (var (key, value) in src)
                if (!dst.TryAdd(key, value))
                    switch (value)
                    {
                        case IReadOnlyDictionary<string, object> srcDict 
                            when dst[key] is IDictionary<string, object> dstDict:
                            MergeDictionary(srcDict, dstDict);
                            break;
                        case ICollection<object> srcEnum
                            when dst[key] is IEnumerable<object> dstEnum:
                            MergeCollections(srcEnum, dstEnum);
                            break;
                        default:
                            dst[key] = value;
                            break;
                    }
        }

        /// <summary>
        /// Объединяет две коллекции, добавляя в srcEnum уникальные элементы из dstEnum
        /// </summary>
        /// <param name="srcEnum">Исходная коллекция (изменяется in-place)</param>
        /// <param name="dstEnum">Коллекция элементов для добавления</param>
        private static void MergeCollections(ICollection<object> srcEnum, IEnumerable<object> dstEnum)
        {
            foreach (var o in dstEnum)
                if (!srcEnum.Contains(o))
                    srcEnum.Add(o);
        }
    }
}