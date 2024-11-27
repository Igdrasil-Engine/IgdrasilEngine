using IgdrasilEngine.Engine.IO.AssetBundle;

namespace IgdrasilEngine.Engine.IO.Serializables;

public interface IAssetSerializable
{
    void Serialize(BundleDataBlock block, AssetBundle.AssetBundle bundle, IDictionary<object, BundleDataBlock> blocks);
    void Deserialize(BundleDataBlock block, AssetBundle.AssetBundle bundle, IDictionary<Guid, object> objects);
}