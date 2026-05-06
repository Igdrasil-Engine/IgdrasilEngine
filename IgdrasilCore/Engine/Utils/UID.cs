namespace IgdrasilEngine.Engine.Utils
{
    /// <summary>
    /// Утилиты для генерации уникальных идентификаторов
    /// </summary>
    public static class UID
    {
        /// <summary>
        /// Генератор случайных чисел для создания уникальных идентификаторов
        /// </summary>
        private static readonly Random Random = new(Random.Shared.NextULong());
        /// <summary>
        /// Наборы исключенных long идентификаторов для предотвращения коллизий
        /// </summary>
        private static readonly HashSet<long> LongExclude = [];
        /// <summary>
        /// Наборы исключенных int идентификаторов для предотвращения коллизий
        /// </summary>
        private static readonly HashSet<int> IntExclude = [];
        /// <summary>
        /// Генерирует уникальный long идентификатор, исключая указанные значения
        /// </summary>
        /// <param name="exclude">Коллекция значений для исключения</param>
        /// <returns>Уникальный long идентификатор</returns>
        public static long GenerateLong(ICollection<long> exclude)
        {
            var id = Random.NextLong();
            while (exclude.Contains(id)) 
                id = Random.NextLong();
            try { exclude.Add(id); } catch { /*ignored*/ }
            return id;
        }
        /// <summary>
        /// Генерирует уникальный long идентификатор, исключая указанные значения
        /// </summary>
        /// <param name="exclude">Коллекция значений для исключения</param>
        /// <returns>Уникальный long идентификатор</returns>
        public static long GenerateLong(IEnumerable<long> exclude)
        {
            var id = Random.NextLong();
            while (exclude.Contains(id)) 
                id = Random.NextLong();
            return id;
        }
        /// <summary>
        /// Генерирует уникальный long идентификатор
        /// </summary>
        /// <returns>Уникальный long идентификатор</returns>
        public static long GenerateLong() => GenerateLong(LongExclude);
        /// <summary>
        /// Сбрасывает набор исключенных long идентификаторов
        /// </summary>
        public static void ResetLong() => LongExclude.Clear();
    
        /// <summary>
        /// Генерирует уникальный int идентификатор, исключая указанные значения
        /// </summary>
        /// <param name="exclude">Коллекция значений для исключения</param>
        /// <returns>Уникальный int идентификатор</returns>
        public static int GenerateInt(ICollection<int> exclude)
        {
            var id = Random.NextInt();
            while (exclude.Contains(id)) 
                id = Random.NextInt();
            try { exclude.Add(id); } catch { /*ignored*/ }
            return id;
        }
        /// <summary>
        /// Генерирует уникальный int идентификатор, исключая указанные значения
        /// </summary>
        /// <param name="exclude">Коллекция значений для исключения</param>
        /// <returns>Уникальный int идентификатор</returns>
        public static int GenerateInt(IEnumerable<int> exclude)
        {
            var id = Random.NextInt();
            while (exclude.Contains(id)) 
                id = Random.NextInt();
            return id;
        }
        /// <summary>
        /// Генерирует уникальный int идентификатор
        /// </summary>
        /// <returns>Уникальный int идентификатор</returns>
        public static int GenerateInt() => GenerateInt(IntExclude);
        /// <summary>
        /// Сбрасывает набор исключенных int идентификаторов
        /// </summary>
        public static void ResetInt() => IntExclude.Clear();
    }
}