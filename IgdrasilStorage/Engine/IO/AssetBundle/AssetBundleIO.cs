namespace IgdrasilEngine.Engine.IO.AssetBundle;

public static class AssetBundleIO
{
    public static void Save(string path, IAssetBundleSerializer serializer, AssetBundle bundle)
    {
        File.WriteAllBytes(path, serializer.Serialize(bundle));
    }
    public static AssetBundle? Load(string path, IAssetBundleSerializer serializer)
    {
        return serializer.Deserialize(File.ReadAllBytes(path));
    }
}