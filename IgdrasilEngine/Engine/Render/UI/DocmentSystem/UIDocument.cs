using System.Globalization;
using System.Text;
using System.Xml.Serialization;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.Serializables;
using IgdrasilEngine.Engine.Render.UI.Components;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem.Attributes;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem.Processing;

namespace IgdrasilEngine.Engine.Render.UI.DocmentSystem;

[XmlRoot("document")]
public class UIDocument : UIElement, IBinarySerializable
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

    protected override void OnRender(DocumentDrawer.RenderProcessor processor)
    {
        // processor.DrawRect();
        Children.ForEach(child => child.OnRenderIfEnabled(processor));
    }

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

    public byte[] Serialize() => Encoding.UTF8.GetBytes(Serialize(this));

    public void Deserialize(byte[] data)
    {
        var document = Deserialize(Encoding.UTF8.GetString(data));
        Id = document.Id;
        Class = document.Class;
        Margin = document.Margin;
        Padding = document.Padding;
        BorderWidth = document.BorderWidth;
        BorderRadius = document.BorderRadius;
        Background = document.Background;
        Foreground = document.Foreground;
        BorderColor = document.BorderColor;
        Children = document.Children;
    }
}