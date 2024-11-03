using System.Globalization;
using System.Xml.Serialization;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.UI.DocmentSystem.Attributes;
using IgdrasilEngine.Engine.UI.DocmentSystem.Processing;

namespace IgdrasilEngine.Engine.UI.DocmentSystem;

[XmlRoot("document")]
public class UIDocument : UIElement
{
    public override string ElementName => "document";

    [XmlIgnore]
    public float Width = 1280;
    [XmlAttribute("width"), StyleProperty("width")]
    public string width
    {
        get => Width.ToString(CultureInfo.InvariantCulture); 
        set => Width = float.Parse(TextProcessor.Execute(value, new Dictionary<string, string>()), CultureInfo.InvariantCulture);
    }
    
    [XmlIgnore]
    public float Height = 720;
    [XmlAttribute("height"), StyleProperty("height")]
    public string height
    {
        get => Height.ToString(CultureInfo.InvariantCulture); 
        set => Height = float.Parse(TextProcessor.Execute(value, new Dictionary<string, string>()), CultureInfo.InvariantCulture);
    }
    
    [XmlElement("item")]
    public List<UIElement> Children = [];


    public static UIDocument? Deserialize(string document) => XmlUtils.Deserialize(document, typeof(UIDocument)) as UIDocument;
    public static string Serialize(UIDocument document) => XmlUtils.Serialize(document);
    
    
    public override UIElement CloneElement() =>
        new UIDocument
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
            
            Children = Children.Select(child => child.CloneElement()).ToList()
        };
}