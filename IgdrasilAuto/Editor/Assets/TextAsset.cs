namespace IgdrasilEngine.Editor.Assets;

public struct TextAsset
{
    public string Text { get; private set; }

    public TextAsset(string text)
    {
        Text = text;
    }
}