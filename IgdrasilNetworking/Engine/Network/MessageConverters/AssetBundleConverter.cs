using IgdrasilEngine.Engine.IO.AssetBundle;

namespace IgdrasilEngine.Engine.Network.MessageConverters;

public class AssetBundleConverter<T> : IMessageConverter<T> where T : GameObject
{
    private IAssetBundleSerializer _serializer;

    public AssetBundleConverter(IAssetBundleSerializer serializer) => _serializer = serializer;

    public byte[] Encode(T obj)
    {
        AssetBundle bundle = [];
        bundle.Serialize(obj);
        return _serializer.Serialize(bundle);
    }

    public T Decode(byte[] data)
    {
        var bundle = _serializer.Deserialize(data);
        return (T) bundle.Deserialize(bundle.Guids.First());
    }
}