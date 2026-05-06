using System.Diagnostics.CodeAnalysis;

namespace IgdrasilLogging.Engine.Logging
{
    /// <summary>
    /// Интерфейс логгера
    /// </summary>
    public interface ILogger
    {
        /// <summary>
        /// Логирование информационного сообщения
        /// </summary>
        public void Info() => Info(string.Empty);
        /// <summary>
        /// Логирование информационного сообщения
        /// </summary>
        /// <param name="message">Сообщение для логирования</param>
        public void Info(
#if !NETSTANDARD2_1
    
#if !NETSTANDARD2_1
    [StringSyntax(StringSyntaxAttribute.CompositeFormat)] 
#endif

#endif
            string message);
        /// <summary>
        /// Логирование информационного сообщения с форматированием
        /// </summary>
        /// <param name="message">Сообщение для логирования с форматированием</param>
        /// <param name="data">Данные для форматирования сообщения</param>
        public void Info(
#if !NETSTANDARD2_1
    
#if !NETSTANDARD2_1
    [StringSyntax(StringSyntaxAttribute.CompositeFormat)] 
#endif

#endif
    string message, params object[] data);
        
        
        /// <summary>
        /// Логирование предупреждающего сообщения
        /// </summary>
        public void Warning() => Warning(string.Empty);
        /// <summary>
        /// Логирование предупреждающего сообщения
        /// </summary>
        /// <param name="message">Сообщение для логирования</param>
        public void Warning(string message);
        /// <summary>
        /// Логирование предупреждающего сообщения с форматированием
        /// </summary>
        /// <param name="message">Сообщение для логирования с форматированием</param>
        /// <param name="data">Данные для форматирования сообщения</param>
        public void Warning(
#if !NETSTANDARD2_1
    [StringSyntax(StringSyntaxAttribute.CompositeFormat)] 
#endif
string message, params object[] data);
    
        /// <summary>
        /// Логирование сообщения об ошибке
        /// </summary>
        public void Error() => Error(string.Empty);
        /// <summary>
        /// Логирование сообщения об ошибке
        /// </summary>
        /// <param name="message">Сообщение для логирования</param>
        public void Error(string message);
        /// <summary>
        /// Логирование сообщения об ошибке с форматированием
        /// </summary>
        /// <param name="message">Сообщение для логирования с форматированием</param>
        /// <param name="data">Данные для форматирования сообщения</param>
        public void Error(
#if !NETSTANDARD2_1
    [StringSyntax(StringSyntaxAttribute.CompositeFormat)] 
#endif
string message, params object[] data);
    
        /// <summary>
        /// Логирование фатального сообщения
        /// </summary>
        public void Fatal() => Fatal(string.Empty);
        /// <summary>
        /// Логирование фатального сообщения
        /// </summary>
        /// <param name="message">Сообщение для логирования</param>
        public void Fatal(string message);
        /// <summary>
        /// Логирование фатального сообщения с форматированием
        /// </summary>
        /// <param name="message">Сообщение для логирования с форматированием</param>
        /// <param name="data">Данные для форматирования сообщения</param>
        public void Fatal(
#if !NETSTANDARD2_1
    [StringSyntax(StringSyntaxAttribute.CompositeFormat)] 
#endif
string message, params object[] data);
    
        /// <summary>
        /// Логирование отладочного сообщения
        /// </summary>
        public void Debug() => Debug(string.Empty);
        /// <summary>
        /// Логирование отладочного сообщения
        /// </summary>
        /// <param name="message">Сообщение для логирования</param>
        public void Debug(string message);
        /// <summary>
        /// Логирование отладочного сообщения с форматированием
        /// </summary>
        /// <param name="message">Сообщение для логирования с форматированием</param>
        /// <param name="data">Данные для форматирования сообщения</param>
        public void Debug(
#if !NETSTANDARD
    [StringSyntax(StringSyntaxAttribute.CompositeFormat)] 
#endif
string message, params object[] data);
        /// <summary>
        /// Логирование сообщения вводящего в ступор (WTF)
        /// </summary>
        public void Wtf() => Wtf(string.Empty);
        /// <summary>
        /// Логирование сообщения вводящего в ступор (WTF)
        /// </summary>
        /// <param name="message">Сообщение для логирования</param>
        public void Wtf(string message);
        /// <summary>
        /// Логирование сообщения вводящего в ступор (WTF) с форматированием
        /// </summary>
        /// <param name="message">Сообщение для логирования с форматированием</param>
        /// <param name="data">Данные для форматирования сообщения</param>
        public void Wtf(
#if !NETSTANDARD2_1
    [StringSyntax(StringSyntaxAttribute.CompositeFormat)] 
#endif
string message, params object[] data);
    }
}