namespace IgdrasilLogging.Engine.Logging
{
    /// <summary>
    /// Контекст логирования
    /// </summary>
    public class LoggingContext : IDisposable
    {
        /// <summary>
        /// Писатели для вывода логов
        /// </summary>
        private readonly List<TextWriter> _writers;

        /// <summary>
        /// Контекст логирования
        /// </summary>
        /// <param name="writers">Писатели для вывода логов</param>
        public LoggingContext(params TextWriter[] writers)
        {
            _writers = writers.ToList();
        }

        /// <summary>
        /// Уровень логирования
        /// </summary>
        public LoggingLevel Level { get; set; } = LoggingLevel.Default;
        /// <summary>
        /// Добавляет писатель для логирования
        /// </summary>
        /// <param name="writer">Писатель для логирования</param>
        public void AddWriter(TextWriter writer)
        {
            lock (_writers)
                _writers.Add(writer);
        }

        /// <summary>
        /// Записывает строку в лог
        /// </summary>
        /// <param name="message">Сообщение для записи</param>
        public void WriteLine(string message)
        {
            lock (_writers)
                foreach (var writer in _writers)
                {
                    writer.WriteLine(message);
                    writer.Flush();
                }
        }

        /// <summary>
        /// Записывает сообщение в лог без перехода на новую строку
        /// </summary>
        /// <param name="message">Сообщение для записи</param>
        public void Write(string message)
        {
            lock (_writers)
                foreach (var writer in _writers)
                {
                    writer.Write(message);
                    writer.Flush();
                }
        }

        /// <summary>
        /// Освобождает ресурсы контекста логирования
        /// </summary>
        public void Dispose()
        {
            lock (_writers)
                foreach (var writer in _writers)
                    writer.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}