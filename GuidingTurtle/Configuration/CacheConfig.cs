namespace GuidingTurtle.Configuration
{
    /// <summary>
    /// Конфигурация кеширования
    /// </summary>
    public class CacheConfig
    {
        /// <summary>
        /// Включено ли кеширование
        /// </summary>
        public bool EnableCaching { get; set; } = false;

        /// <summary>
        /// Директория для хранения кеша
        /// </summary>
        public string CacheDirectory { get; set; } = "cache";

    }
}