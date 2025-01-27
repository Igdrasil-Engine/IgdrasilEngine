using System.Xml.Serialization;
using IgdrasilEngine.Engine.Render.UI.Components;

namespace IgdrasilEngine.Engine.Render.UI.DocmentSystem.Elements;

[XmlRoot("button")]
public class Button : UIElement
{
    public override string ElementName => "button";

    private object? _content;
    [XmlElement("content")]
    public object? Content
    {
        get => _content; 
        set => _content = value;
    }

    protected override void OnRender(DocumentDrawer.RenderProcessor processor)
    {
        throw new NotImplementedException();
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
            
            Content = Content,
        };
}