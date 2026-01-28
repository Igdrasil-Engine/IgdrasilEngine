using System.Text;

namespace IgdrasilEngine.Engine.Exceptions;
/// <summary>
/// Исключение, возникающее при отсутствии контекста рендеринга
/// </summary>
public class RenderContextException : IgdrasilException
{
    /// <summary>
    /// Инициализирует новое исключение RenderContextException
    /// </summary>
    public RenderContextException() : base("Render context not exists!")
    {
        Igdrasil.Logger.Error("Render context not exists!");
    }
    /// <summary>
    /// Записывает дополнительную информацию об исключении в лог
    /// </summary>
    /// <param name="builder">Строковый билдера для записи информации</param>
    public override void WriteAdditionalData(StringBuilder builder) =>
        builder.AppendLine("Render Context Exists: False");

    /// <summary>
    /// Дополнительные теги исключения
    /// </summary>
    public override string[] AdditionalTags => [ExceptionTags.Render];
}