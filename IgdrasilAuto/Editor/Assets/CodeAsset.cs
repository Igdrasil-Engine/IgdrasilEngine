namespace IgdrasilEngine.Editor.Assets;

public struct CodeAsset
{
    public string Text { get; private set; }

    public CodeAsset(string text)
    {
        Text = text;
    }
}