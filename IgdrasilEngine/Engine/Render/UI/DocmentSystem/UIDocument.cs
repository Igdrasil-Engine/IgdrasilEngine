using System.Globalization;
using System.Reflection;
using System.Xml.Serialization;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Render.UI.Components;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem.Attributes;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem.Processing;

namespace IgdrasilEngine.Engine.Render.UI.DocmentSystem;

[XmlRoot("document")]
public class UIDocument : UIElement
{
    private static XmlAttributeOverrides _overrides;
    static UIDocument()
    {
        _overrides = new XmlAttributeOverrides();
        var attributes = new XmlAttributes();
        
        foreach (var type in AppDomain.CurrentDomain.GetAssemblies().SelectMany(assembly => assembly.GetTypes())
                     .Where(type => typeof(UIElement).IsAssignableFrom(type)))
            attributes.XmlElements.Add(new XmlElementAttribute(type.GetCustomAttribute<XmlRootAttribute>()?.ElementName,type));
        _overrides.Add(typeof(UIElement), nameof(Children), attributes);
        
    }
    
    public static UIDocument? Deserialize(string document) => XmlUtils.Deserialize<UIDocument>(document, _overrides);
    public static string Serialize(UIDocument document) => XmlUtils.Serialize(document, _overrides);
    
    public override string ElementName => "document";

    [XmlIgnore]
    public float Width = 1280;
    [XmlAttribute("width")]
    public string? WidthString
    {
        get => System.Math.Abs(Width - 1280) < 1e-5 ? null : Width.ToString(CultureInfo.InvariantCulture); 
        set => Width = value == null ? 1280 : float.Parse(TextProcessor.Execute(value, new Dictionary<string, string>()), CultureInfo.InvariantCulture);
    }
    [XmlIgnore]
    public float Height = 720;
    [XmlAttribute("height")]
    public string? HeightString
    {
        get => System.Math.Abs(Height - 720) < 1e-5 ? null : Height.ToString(CultureInfo.InvariantCulture); 
        set => Height = value == null ? 720 : float.Parse(TextProcessor.Execute(value, new Dictionary<string, string>()), CultureInfo.InvariantCulture);
    }

    protected override float PointWidth => 1f / Width;
    protected override float PointHeight => 1f / Height;

    protected override void OnRender(DocumentDrawer.DocumentProcessor processor)
    {
        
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
}