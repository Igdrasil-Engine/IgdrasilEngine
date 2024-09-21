namespace IgdrasilEngine.Engine.IO.AssetBundle;

public class BundleDataBlock
{
    public Guid GUID { get; private set; }
    public Type Type { get; private set; }
    public Dictionary<string, IReference> References { get; } = new();

    public BundleDataBlock(Guid guid, Type type)
    {
        GUID = guid;
        Type = type;
    }
}