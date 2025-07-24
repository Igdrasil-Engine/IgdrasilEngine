using IgdrasilLogging.Engine.Logging.Loggers;

namespace IgdrasilLogging.Engine.Logging;

public static class LoggerFactory
{
    public static ILogger CreateLogger(string tag, LoggingContext context) => new SimpleContextLogger(tag, context);
}