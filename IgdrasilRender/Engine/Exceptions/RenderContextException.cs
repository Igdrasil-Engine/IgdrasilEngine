using System.Text;

namespace IgdrasilEngine.Engine.Exceptions;

public class RenderContextException : IgdrasilException
{

    public RenderContextException() : base("Render context not exists!")
    {
        Igdrasil.Logger.Error("Render context not exists!");
    }

    public override void WriteAdditionalData(StringBuilder builder) =>
        builder.AppendLine("Render Context Exists: False");


    public override string[] AdditionalTags => [ExceptionTags.Render];
}