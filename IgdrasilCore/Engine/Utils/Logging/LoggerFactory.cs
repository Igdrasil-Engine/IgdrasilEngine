using IgdrasilEngine.Engine.Utils.Logging.Loggers;

namespace IgdrasilEngine.Engine.Utils.Logging;

public static class LoggerFactory
{
    public static ILogger CreateLogger(string tag, LoggingContext context) => new SimpleContextLogger(tag, context);
}