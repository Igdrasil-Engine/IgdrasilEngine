using System.Xml.Serialization;
using IgdrasilEngine.Engine.Render.UI_Old.Components;
using IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Attributes;
using IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Processing;

namespace IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Elements;

[XmlRoot("img")]
public class Image : UIElement
{
    public override string ElementName => "img";

    private string _source;
    [XmlAttribute("source"), StyleProperty("source")]
    public string Source
    {
        get => _source; 
        set => _source = TextProcessor.Execute(value, new Dictionary<string, string>());
    }

    protected override void OnRender(DocumentDrawer.DocumentProcessor processor) => 
        processor.DrawImage(BoundaryBox, _source, Foreground);

    public override UIElement CloneElement() =>
        new Image
        {
            Id = Id,
            Class = Class,
            Margin = Margin,
            Padding = Padding,
            BorderWidth = BorderWidth,
            BorderRadius = BorderRadius,
            Background = Background,
            Foreground = Foreground,
            BorderColor = BorderColor,
            
            Source = Source
        };
}