using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using Pastel;

namespace IgdrasilLogging.Engine.Logging.Loggers
{
    internal class SimpleContextLogger : ILogger
    {
        private readonly string _tag;
        private readonly LoggingContext _context;

        public SimpleContextLogger(string tag, LoggingContext context)
        {
            _tag = tag;
            _context = context;
        }

        private string FormatContextData(string type, string message) => 
            $"{DateTime.Now:dd-MM-yyyy HH:mm:ss.fff} - ({Thread.CurrentThread.Name ?? "Unnamed Thread"}) [{_tag}] {type}: {message}";

        public void Info(string message)
        {
            if ((_context.Level & LoggingLevel.Info) == LoggingLevel.Info)
                _context.WriteLine(FormatContextData("INFO", message));
        }

        public void Info(
#if !NETSTANDARD
    [StringSyntax(StringSyntaxAttribute.CompositeFormat)] 
#endif
string message, params object[] data) => 
            Info(string.Format(message, data));

        public void Warning(string message)
        {
            if ((_context.Level & LoggingLevel.Warning) == LoggingLevel.Warning)
                _context.WriteLine(FormatContextData("WARN", message).Pastel(Color.Orange));
        }

        public void Warning(
#if !NETSTANDARD
    [StringSyntax(StringSyntaxAttribute.CompositeFormat)] 
#endif
string message, params object[] data) => 
            Warning(string.Format(message, data));

        public void Error(string message)
        {
            if ((_context.Level & LoggingLevel.Error) == LoggingLevel.Error)
                _context.WriteLine(FormatContextData("ERROR", message).Pastel(Color.Red));
        }

        public void Error(
#if !NETSTANDARD
    [StringSyntax(StringSyntaxAttribute.CompositeFormat)] 
#endif
string message, params object[] data) => 
            Error(string.Format(message, data));

    
        public void Debug(string message)
        {
            if ((_context.Level & LoggingLevel.Debug) == LoggingLevel.Debug)
                _context.WriteLine(FormatContextData("DEBUG", message).Pastel(Color.RoyalBlue));
        }

        public void Debug(
#if !NETSTANDARD
    [StringSyntax(StringSyntaxAttribute.CompositeFormat)] 
#endif
string message, params object[] data) => 
            Debug(string.Format(message, data));

        public void Wtf(string message)
        {
            if ((_context.Level & LoggingLevel.Wtf) == LoggingLevel.Wtf)
                _context.WriteLine(FormatContextData("WTF", message).Pastel(Color.Magenta));
        }

        public void Wtf(
#if !NETSTANDARD
    [StringSyntax(StringSyntaxAttribute.CompositeFormat)] 
#endif
string message, params object[] data) => 
            Wtf(string.Format(message, data));
    
        public void Fatal(string message)
        {
            if ((_context.Level & LoggingLevel.Fatal) == LoggingLevel.Fatal)
                _context.WriteLine(FormatContextData("FATAL", message).Pastel(Color.DarkRed));
        }

        public void Fatal(
#if !NETSTANDARD
    [StringSyntax(StringSyntaxAttribute.CompositeFormat)] 
#endif
string message, params object[] data) => 
            Fatal(string.Format(message, data));
    }
}