using IgdrasilLogging.Engine.Logging.Loggers;

namespace IgdrasilLogging.Engine.Logging
{
    /// <summary>
    /// Фабрика для создания логгеров
    /// </summary>
    public static class LoggerFactory
    {
        /// <summary>
        /// Создает логгер с простым контекстом
        /// </summary>
        /// <param name="tag">Тег для логгера</param>
        /// <param name="context">Контекст логирования</param>
        /// <returns>Созданный логгер</returns>
        public static ILogger CreateLogger(string tag, LoggingContext context) => new SimpleContextLogger(tag, context);

        public static ILogger NullLogger { get; } = new NullLogger();
    }
}