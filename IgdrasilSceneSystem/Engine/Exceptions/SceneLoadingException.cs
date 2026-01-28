namespace IgdrasilEngine.Engine.Exceptions;

/// <summary>
/// Исключение, возникающее при ошибке загрузки сцены
/// </summary>
/// <param name="message">Сообщение об ошибке</param>
public class SceneLoadingException(string? message) : IgdrasilException(message)
{
    /// <summary>
    /// Дополнительные теги для классификации исключения
    /// </summary>
    public override string[] AdditionalTags => [ "Scene" , ExceptionTags.Assets, ExceptionTags.IO];
}