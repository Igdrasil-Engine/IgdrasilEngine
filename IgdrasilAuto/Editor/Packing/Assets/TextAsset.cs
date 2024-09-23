namespace IgdrasilAuto.Editor.Packing.Assets;

internal struct TextAsset
{
    public string Text { get; private set; }

    public TextAsset(string text)
    {
        Text = text;
    }
}