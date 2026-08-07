using IgdrasilLogging.Engine.Logging;

namespace IgdrasilEngine.Engine.Scripting.Modules;

/// <summary>
/// Модуль логирования для скриптов Igdrasil Scripting
/// </summary>
/// <typeparam name="T"></typeparam>
/// <param name="logger"></param>
public class LoggingModule<T>(ILogger logger) : Module<T> where T : IModuleInterface
{
    /// <summary>
    /// Имя модуля в системе Igdrasil Scripting
    /// </summary>
    public override string Name => "logging";
    /// <summary>
    /// Инициализация модуля с регистрацией функций логирования
    /// </summary>
    /// <param name="moduleInterface">Интерфейс модуля</param>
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