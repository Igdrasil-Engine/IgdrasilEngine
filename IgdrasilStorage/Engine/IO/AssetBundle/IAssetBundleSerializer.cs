namespace IgdrasilEngine.Engine.IO.AssetBundle;

public interface IAssetBundleSerializer
{
    public byte[] Serialize(AssetBundle container);
    public AssetBundle? Deserialize(byte[] data);
}