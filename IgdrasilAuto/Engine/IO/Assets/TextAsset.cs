using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.IO.Assets;

public struct TextAsset
{
    [SerializableField] public string Text { get; private set; }

    public TextAsset(string text)
    {
        Text = text;
    }
}