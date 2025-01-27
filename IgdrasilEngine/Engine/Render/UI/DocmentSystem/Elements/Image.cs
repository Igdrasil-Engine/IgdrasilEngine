using System.Xml.Serialization;
using IgdrasilEngine.Engine.Render.UI.Components;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem.Attributes;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem.Processing;

namespace IgdrasilEngine.Engine.Render.UI.DocmentSystem.Elements;

[XmlRoot("button")]
public class Image : UIElement
{
    public override string ElementName => "button";

    private string _source;
    [XmlAttribute("source"), StyleProperty("source")]
    public string Source
    {
        get => _source; 
        set => _source = TextProcessor.Execute(value, new Dictionary<string, string>());
    }

    protected override void OnRender(DocumentDrawer.RenderProcessor processor)
    {
        throw new NotImplementedException();
    }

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