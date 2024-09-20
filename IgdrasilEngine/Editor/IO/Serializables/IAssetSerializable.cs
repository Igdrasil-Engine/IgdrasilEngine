using IgdrasilEngine.Engine.IO.AssetBundle;

namespace IgdrasilEngine.Editor.IO.Serializables;

public interface IAssetSerializable
{
    public void Serialize(BundleDataBlock block, AssetBundle bundle);
    public void Deserialize(BundleDataBlock block, AssetBundle bundle);
}