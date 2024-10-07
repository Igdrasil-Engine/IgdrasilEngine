using IgdrasilEngine.Engine.IO.AssetBundle;

namespace IgdrasilEngine.Editor.IO.Serializables;

public interface IAssetSerializable
{
    public void Serialize(BundleDataBlock block, AssetBundle bundle, IDictionary<object, BundleDataBlock> blocks);
    public void Deserialize(BundleDataBlock block, AssetBundle bundle, IDictionary<Guid, object> objects);
}