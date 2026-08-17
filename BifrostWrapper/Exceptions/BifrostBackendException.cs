using System.Runtime.Serialization;
using System.Text;
using IgdrasilEngine.Engine.Bifrost.Core;
using IgdrasilEngine.Engine.Exceptions;

namespace IgdrasilEngine.Engine.Bifrost.Exceptions;

public class BifrostBackendException : IgdrasilException
{

    protected IRenderBackend Backend { get; init; }

    public BifrostBackendException(IRenderBackend backend)
    {
        Backend = backend;
    }

    public BifrostBackendException(IRenderBackend backend, SerializationInfo info, StreamingContext context) : base(info, context)
    {
        Backend = backend;
    }

    public BifrostBackendException(IRenderBackend backend, string? message) : base(message)
    {
        Backend = backend;
    }

    public BifrostBackendException(IRenderBackend backend, string? message, Exception? innerException) : base(message, innerException)
    {
        Backend = backend;
    }

    public override void WriteAdditionalData(StringBuilder builder)
    {
        builder.AppendLine("# Bifrost:");
        builder.AppendLine($"Backend: {Backend.Name}");
    }

    public override string[] AdditionalTags => ["Bifrost", Backend.Name];
}