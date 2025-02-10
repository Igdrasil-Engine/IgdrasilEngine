using System.Xml.Serialization;
using IgdrasilEngine.Engine.Render.UI.Components;

namespace IgdrasilEngine.Engine.Render.UI.DocmentSystem.Elements;

[XmlRoot("div")]
public class Division : UIElement
{
    public override string ElementName => "div";

    public override UIElement CloneElement() =>
        new Division
        {
            Id = Id,
            Class = Class,
            Margin = Margin,
            Padding = Padding,
            BorderWidth = BorderWidth,
            BorderRadius = BorderRadius,
            Background = Background,
            Foreground = Foreground,
            BorderColor = BorderColor
        };
}