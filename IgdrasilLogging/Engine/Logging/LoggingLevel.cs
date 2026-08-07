namespace IgdrasilLogging.Engine.Logging
{
    /// <summary>
    /// Уровни логирования
    /// </summary>
    [Flags]
    public enum LoggingLevel
    {
        Debug = 1,
        Info = 2,
        Warning = 4,
        Error = 8,
        Wtf = 16,
        Fatal = 32,
    
        None = 0,
        OnlyErrors = Error | Fatal,
        OnlyCritical =  Warning | OnlyErrors,
        Default = Info | Wtf | OnlyCritical,
        All = Debug | Default
    }
}