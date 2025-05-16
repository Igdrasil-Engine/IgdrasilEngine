using System.Runtime.Serialization;
using System.Text;

namespace IgdrasilEngine.Engine.Exceptions;

public class IgdrasilException : Exception
{
    protected IgdrasilException()
    {
    }

    [Obsolete("Obsolete")]
    protected IgdrasilException(SerializationInfo info, StreamingContext context) : base(info, context)
    {
    }

    protected IgdrasilException(string? message) : base(message)
    {
    }

    protected IgdrasilException(string? message, Exception? innerException) : base(message, innerException)
    {
    }

    public virtual void WriteAdditionalData(StringBuilder builder) { }

    public virtual string[] AdditionalTags => [];
}