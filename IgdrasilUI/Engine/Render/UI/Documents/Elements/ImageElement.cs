namespace IgdrasilEngine.Engine.Render.UI.Documents.Elements;

public class ImageElement : Element
{
    private string? _source;
    private string? _alt;

    public ImageElement()
    {
        TagName = "image";
    }

    public ImageElement(string source) : this()
    {
        _source = source;
    }

    public string? Source
    {
        get => _source;
        set
        {
            if (_source == value) return;
            var old = _source;
            _source = value;
            InvokeValueChange("source", value, old);
        }
    }

    public string? Alt
    {
        get => _alt;
        set
        {
            if (_alt == value) return;
            var old = _alt;
            _alt = value;
            InvokeValueChange("alt", value, old);
        }
    }
}
