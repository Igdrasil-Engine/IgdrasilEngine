namespace IgdrasilEngine.Engine.Exceptions;

public class SceneLoadingException(string? message) : IgdrasilException(message)
{

    public override string[] AdditionalTags => [ "Scene" , ExceptionTags.Assets, ExceptionTags.IO];
}