using System.Text;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;

namespace IgdrasilEngine.Engine.Exceptions;

public class AssetBundleException : IgdrasilException
{
    private static readonly IAssetBundleSerializer Serializer = new AssetBundleXmlSerializer();
    private readonly AssetBundle _bundle;

    public AssetBundleException(AssetBundle bundle)
    {
        _bundle = bundle;
    }

    public AssetBundleException(AssetBundle bundle, string? message) : base(message)
    {
        _bundle = bundle;
    }

    public AssetBundleException(AssetBundle bundle, string? message, Exception? innerException) : base(message, innerException)
    {
        _bundle = bundle;
    }

    public override void WriteAdditionalData(StringBuilder builder)
    {
        builder.AppendLine("## Asset Bundle:");
        builder.AppendLine("```");
        builder.AppendLine(Encoding.UTF8.GetString(Serializer.Serialize(_bundle)));
        builder.AppendLine("```");
    }

    public override string[] AdditionalTags => [ExceptionTags.IO, ExceptionTags.AssetBundle];
}