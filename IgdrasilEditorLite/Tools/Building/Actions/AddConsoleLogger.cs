using Microsoft.Build.Framework;
using Microsoft.Build.Logging;

namespace IgdrasilEditorLite.Tools.Building.Actions;

public class AddConsoleLogger : IBuildAction
{
    public string? LoggerListVar;
    public LoggerVerbosity? LoggerVerbosity;
    public void Execute(Dictionary<string, object?> env)
    {
        if (LoggerListVar == null)
            throw new NullReferenceException("LoggerListVar is null!");
        if (!env.ContainsKey(LoggerListVar)) 
            env.Add(LoggerListVar, new List<ILogger>());
        if (env[LoggerListVar] is not List<ILogger> loggers) 
            throw new ArgumentException($"Variable {LoggerListVar} already exists!");
        loggers.Add(new ConsoleLogger(LoggerVerbosity ?? Microsoft.Build.Framework.LoggerVerbosity.Detailed));
    }
}