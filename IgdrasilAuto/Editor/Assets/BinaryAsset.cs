namespace IgdrasilEngine.Editor.Assets;

public struct BinaryAsset
{
    public byte[] Data { get; private set; }

    public BinaryAsset(byte[] data)
    {
        Data = data;
    }
}