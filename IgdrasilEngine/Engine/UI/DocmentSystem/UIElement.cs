using System.Globalization;
using System.Xml.Serialization;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Render;
using IgdrasilEngine.Engine.UI.DocmentSystem.Attributes;
using IgdrasilEngine.Engine.UI.DocmentSystem.Docments;
using IgdrasilEngine.Engine.UI.DocmentSystem.Processing;
using Button = IgdrasilEngine.Engine.UI.DocmentSystem.Docments.Button;

namespace IgdrasilEngine.Engine.UI.DocmentSystem;

[XmlInclude(typeof(Button))]
[XmlInclude(typeof(Image))]
public abstract class UIElement : ICloneable
{
    
    [XmlIgnore]
    public abstract string ElementName { get; }

    private string? _id;
    [XmlAttribute("id"), StyleProperty("id")]
    public string? Id
    {
        get => _id; 
        set => _id = value == null ? null : TextProcessor.Execute(value, new Dictionary<string, string>());
    }

    private string? _class;
    [XmlAttribute("class"), StyleProperty("class")]
    public string? Class
    {
        get => _class; 
        set => _class = value == null ? null : TextProcessor.Execute(value, new Dictionary<string, string>());
    }
    
    
    [XmlIgnore]
    public ShiftBox Margin = new(0);
    [XmlAttribute("margin"), StyleProperty("margin")]
    public string margin {
        get => Converters.EncodeShiftBox(Margin);
        set => Margin = Converters.ParseShiftBox(value);
    }
    
    [XmlIgnore]
    public ShiftBox Padding = new(5);
    [XmlAttribute("padding"), StyleProperty("padding")]
    public string padding {
        get => Converters.EncodeShiftBox(Padding);
        set => Padding = Converters.ParseShiftBox(value);
    }
    
    [XmlIgnore]
    public ShiftBox BorderRadius = new(1);
    [XmlAttribute("border-radius"), StyleProperty("border-radius")]
    public string borderRadius {
        get => Converters.EncodeShiftBox(BorderRadius);
        set => BorderRadius = Converters.ParseShiftBox(value);
    }
    
    [XmlIgnore]
    public float BorderWidth = 1;
    [XmlAttribute("border-width"), StyleProperty("border-width")]
    public string borderWidth {
        get => BorderWidth.ToString(CultureInfo.InvariantCulture);
        set => BorderWidth = float.Parse(TextProcessor.Execute(value, new Dictionary<string, string>()), CultureInfo.InvariantCulture);
    }

    [XmlIgnore]
    public Vector4 Background = Colors.Black;
    [XmlAttribute("background"), StyleProperty("background")]
    public string background {
        get => Converters.EncodeColor(Background);
        set => Background = Converters.ParseColor(value);
    }
    
    [XmlIgnore]
    public Vector4 Foreground = Colors.White;
    [XmlAttribute("foreground"), StyleProperty("foreground")]
    public string foreground {
        get => Converters.EncodeColor(Foreground);
        set => Foreground = Converters.ParseColor(value);
    }
    
    [XmlIgnore]
    public Vector4 BorderColor = Colors.White;
    [XmlAttribute("border-color"), StyleProperty("border-color")]
    public string borderColor {
        get => Converters.EncodeColor(BorderColor);
        set => BorderColor = Converters.ParseColor(value);
    }

    public virtual void OnContextMenu(UIElement menu) {}

    public abstract UIElement CloneElement();
    public object Clone() => CloneElement();
}