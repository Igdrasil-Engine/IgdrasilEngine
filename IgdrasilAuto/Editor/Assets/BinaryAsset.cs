using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Editor.Assets;

public struct BinaryAsset
{
    [SerializableField] public byte[] Data { get; private set; }

    public BinaryAsset(byte[] data)
    {
        Data = data;
    }
}