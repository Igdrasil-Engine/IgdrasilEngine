using System.Xml.Serialization;

namespace IgdrasilEngine.Engine.UI.DocmentSystem.Docments;

[XmlRoot("button")]
public class Button : UIElement
{
    public override string ElementName => "button";

    private ICloneable? _content;
    [XmlElement("content")]
    public ICloneable? Content
    {
        get => _content; 
        set => _content = value;
    }
    
    public override UIElement CloneElement() =>
        new Button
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
            
            Content = Content?.Clone() as ICloneable,
        };
}