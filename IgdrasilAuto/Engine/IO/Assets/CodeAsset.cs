using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.IO.Assets;

public struct CodeAsset
{
    [SerializableField] public string Text { get; private set; }

    public CodeAsset(string text)
    {
        Text = text;
    }
}