using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using Pastel;

namespace IgdrasilEngine.Engine.Utils.Logging.Loggers;

internal class SimpleContextLogger(string tag, LoggingContext context) : ILogger
{
    private string FormatContextData(string type, string message) => 
        $"{DateTime.Now:dd-MM-yyyy HH:mm:ss.fff} - ({Thread.CurrentThread.Name ?? "Unnamed Thread"}) [{tag}] {type}: {message}";

    public void Info(string message) => context.WriteLine(FormatContextData("INFO", message));
    public void Info([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string message, params object[] data) => 
        Info(string.Format(message, data));

    public void Warning(string message) => context.WriteLine(FormatContextData("WARN", message).Pastel(Color.Orange));

    public void Warning([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string message, params object[] data) => 
        Warning(string.Format(message, data));

    public void Error(string message) => context.WriteLine(FormatContextData("ERROR", message).Pastel(Color.Red));

    public void Error([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string message, params object[] data) => 
        Error(string.Format(message, data));

    public void Debug(string message) => context.WriteLine(FormatContextData("DEBUG", message).Pastel(Color.RoyalBlue));

    public void Debug([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string message, params object[] data) => 
        Debug(string.Format(message, data));

    public void Wtf(string message) => context.WriteLine(FormatContextData("WTF", message).Pastel(Color.Magenta));

    public void Wtf([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string message, params object[] data) => 
        Wtf(string.Format(message, data));
}