namespace IgdrasilLogging.Engine.Logging.Loggers
{
    internal class NullLogger : ILogger
    {
        public void Info(string message) {}

        public void Info(string message, params object[] data) {}

        public void Warning(string message) {}

        public void Warning(string message, params object[] data) {}

        public void Error(string message) {}

        public void Error(string message, params object[] data) {}

        public void Fatal(string message) {}

        public void Fatal(string message, params object[] data) {}

        public void Debug(string message) {}

        public void Debug(string message, params object[] data) {}

        public void Wtf(string message) {}

        public void Wtf(string message, params object[] data) {}
    }
}