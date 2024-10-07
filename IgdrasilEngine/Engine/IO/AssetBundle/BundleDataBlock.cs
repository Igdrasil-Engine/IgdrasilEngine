using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEngine.Engine.IO.AssetBundle;

public class BundleDataBlock
{
    [SerializableField] public Guid GUID { get; private set; }
    [SerializableField] public Type Type { get; private set; }
    [SerializableField] public Dictionary<string, IReference> References { get; } = new();

    public BundleDataBlock(Guid guid, Type type)
    {
        GUID = guid;
        Type = type;
    }
}