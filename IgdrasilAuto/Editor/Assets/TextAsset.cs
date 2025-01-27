using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Editor.Assets;

public struct TextAsset
{
    [SerializableField] public string Text { get; private set; }

    public TextAsset(string text)
    {
        Text = text;
    }
}