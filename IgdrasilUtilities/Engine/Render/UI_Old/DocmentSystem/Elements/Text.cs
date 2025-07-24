using System.Globalization;
using System.Xml.Serialization;
using IgdrasilEngine.Engine.Render.UI_Old.Components;
using IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Attributes;
using IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Processing;

namespace IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Elements;

[XmlRoot("text")]
public class Text : UIElement
{
    public override string ElementName => "text";

    [XmlIgnore, StyleProperty("font")]
    public string? FontName;
    
    [XmlIgnore, StyleProperty("font-size")]
    public string? FontSizeString;
    
    [XmlIgnore]
    public float FontSize {
        get => FontSizeString == null ? 10 : float.Parse(TextProcessor.Execute(FontSizeString, new Dictionary<string, string>()), CultureInfo.InvariantCulture);
        set => FontSizeString = System.Math.Abs(value - 10) < 1e-5f ? null : value.ToString(CultureInfo.InvariantCulture);
    }


    [XmlText]
    public string? Content { get; set; }

    protected override void OnRender(DocumentDrawer.DocumentProcessor processor)
    {
        base.OnRender(processor);
        // processor.DrawString();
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
            BorderColor = BorderColor
        };
}