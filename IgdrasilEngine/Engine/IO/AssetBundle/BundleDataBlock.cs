using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.IO.AssetBundle;

public class BundleDataBlock
{
    [SerializableField] public Guid GUID { get; set; }
    [SerializableField] public string Type { get; set; }
    [SerializableField] public Dictionary<string, IReference> References { get; } = new();

    public BundleDataBlock(Guid guid, string type)
    {
        GUID = guid;
        Type = type;
    }
}