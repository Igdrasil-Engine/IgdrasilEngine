using IgdrasilEngine.Engine.Attributes;
using SharpFont;

namespace IgdrasilEngine.Engine.IO.Assets;

public struct FontAsset
{
    [SerializableField] public LoadTarget Target { get; private set; }
    [SerializableField] public byte[] Data { get; private set; }
    [SerializableField] public float Size { get; private set; }

    public FontAsset(byte[] data, LoadTarget target, float size)
    {
        Data = data;
        Target = target;
        Size = size;
    }
}