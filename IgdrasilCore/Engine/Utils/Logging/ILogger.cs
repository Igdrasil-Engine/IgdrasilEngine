using System.Diagnostics.CodeAnalysis;

namespace IgdrasilEngine.Engine.Utils.Logging;

public interface ILogger
{
    public void Info(string message);
    public void Info([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string message, params object[] data);
        
    public void Warning(string message);
    public void Warning([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string message, params object[] data);
    
    public void Error(string message);
    public void Error([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string message, params object[] data);
    
    public void Fatal(string message);
    public void Fatal([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string message, params object[] data);
    
    public void Debug(string message);
    public void Debug([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string message, params object[] data);
    
    public void Wtf(string message);
    public void Wtf([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string message, params object[] data);
}