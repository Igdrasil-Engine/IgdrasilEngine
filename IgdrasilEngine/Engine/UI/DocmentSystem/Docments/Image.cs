using System.Xml.Serialization;
using IgdrasilEngine.Engine.UI.DocmentSystem.Attributes;
using IgdrasilEngine.Engine.UI.DocmentSystem.Processing;

namespace IgdrasilEngine.Engine.UI.DocmentSystem.Docments;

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