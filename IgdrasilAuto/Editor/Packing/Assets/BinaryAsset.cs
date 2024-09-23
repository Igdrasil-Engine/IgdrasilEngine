namespace IgdrasilAuto.Editor.Packing.Assets;

internal struct BinaryAsset
{
    public byte[] Data { get; private set; }

    public BinaryAsset(byte[] data)
    {
        Data = data;
    }
}