using IgdrasilLogging.Engine.Logging;

namespace IgdrasilEngine.Engine.Scripting.Modules;

public class LoggingModule<T>(ILogger logger) : Module<T> where T : IModuleInterface
{
    public override string Name => "logging";
    public override void Initialize(T moduleInterface)
    {
        moduleInterface.RegisterFunction("info", (string message) => logger.Info(message));
        moduleInterface.RegisterFunction("wtf", (string message) => logger.Wtf(message));
        moduleInterface.RegisterFunction("debug", (string message) => logger.Debug(message));
        moduleInterface.RegisterFunction("warning", (string message) => logger.Warning(message));
        moduleInterface.RegisterFunction("error", (string message) => logger.Error(message));
        moduleInterface.RegisterFunction("fatal", (string message) => logger.Fatal(message));
    }
}