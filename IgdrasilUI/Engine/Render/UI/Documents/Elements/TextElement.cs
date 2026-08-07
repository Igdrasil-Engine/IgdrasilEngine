namespace IgdrasilEngine.Engine.Render.UI.Documents.Elements;

public class TextElement : Element
{
    private string _text = string.Empty;

    public TextElement()
    {
        TagName = "text";
    }

    public TextElement(string text) : this()
    {
        _text = text;
    }

    public string Text
    {
        get => _text;
        set
        {
            if (_text == value) return;
            var old = _text;
            _text = value;
            InvokeValueChange("text", value, old);
        }
    }
}
