using System.Globalization;
using System.Xml.Serialization;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Render.UI.Components;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem.Attributes;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem.Elements;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem.Processing;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem.Style;
using Button = IgdrasilEngine.Engine.Render.UI.DocmentSystem.Elements.Button;

namespace IgdrasilEngine.Engine.Render.UI.DocmentSystem;

public abstract class UIElement : ICloneable
{
    public UIElement? Parent { get; private set; }
    
    [XmlIgnore]
    public abstract string ElementName { get; }

    [XmlAttribute("enabled")] public bool Enabled { get; set; }
    [XmlAttribute("id")] public string? Id { get; set; }
    [XmlAttribute("class")] public string? Class { get; set; }
    
    [XmlAttribute("style")] public string? StyleString { get; set; }
    public StyleProperties? Style
    {
        get => StyleString == null ? null : StyleProperties.Deserialize(StyleString); 
        set => StyleString = value == null ? null : StyleProperties.Serialize(value);
    }
    
    
    [XmlIgnore]
    public ShiftBox Margin {
        get => Converters.ParseShiftBox(MarginString, new ShiftBox(0));
        set => MarginString = Converters.EncodeShiftBox(value, new ShiftBox(0));
    }
    [XmlIgnore, StyleProperty("margin")]
    public string? MarginString { get; set; }
    
    [XmlIgnore]
    public ShiftBox Padding {
        get => Converters.ParseShiftBox(PaddingString, new ShiftBox(0));
        set => PaddingString = Converters.EncodeShiftBox(value, new ShiftBox(0));
    }
    [XmlIgnore, StyleProperty("padding")]
    public string? PaddingString { get; set; }
    
    [XmlIgnore]
    public ShiftBox BorderRadius {
        get => Converters.ParseShiftBox(BorderRadiusString, new ShiftBox(0));
        set => BorderRadiusString = Converters.EncodeShiftBox(value, new ShiftBox(0));
    }
    [XmlIgnore, StyleProperty("border-radius")]
    public string? BorderRadiusString { get; set; }
    
    [XmlIgnore]
    public float BorderWidth {
        get => BorderWidthString == null ? 0 : float.Parse(TextProcessor.Execute(BorderWidthString, new Dictionary<string, string>()), CultureInfo.InvariantCulture);
        set => BorderWidthString = value == 0 ? null : value.ToString(CultureInfo.InvariantCulture);
    }
    [XmlIgnore, StyleProperty("border-width")]
    public string? BorderWidthString { get; set; }

    [XmlIgnore]
    public Vector4 Background {
        get => Converters.ParseColor(BackgroundString, Colors.Transparent);
        set => BackgroundString = Converters.EncodeColor(value, Colors.Transparent);
    }
    [XmlIgnore, StyleProperty("background")]
    public string? BackgroundString { get; set; }
    
    [XmlIgnore]
    public Vector4 Foreground {
        get => Converters.ParseColor(ForegroundString, Colors.White);
        set => ForegroundString = Converters.EncodeColor(value, Colors.White);
    }
    [XmlIgnore, StyleProperty("foreground")]
    public string? ForegroundString { get; set; }
    
    [XmlIgnore]
    public Vector4 BorderColor {
        get => Converters.ParseColor(BorderColorString, Colors.Transparent);
        set => BorderColorString = Converters.EncodeColor(value, Colors.Transparent);
    }
    [XmlIgnore, StyleProperty("border-color")]
    public string? BorderColorString { get; set; }
    
    public List<UIElement> Children = [];

    protected virtual float PointWidth => Parent?.PointWidth ?? 1e-3f;
    protected virtual float PointHeight => Parent?.PointHeight ?? 1e-3f;
    
    protected virtual Box2 BoundaryBox
    {
        get
        {
            if (Parent == null) return new Box2(0, 0, 1, 1);
            var box = Parent.ContentBox;
            var x0 = box.Min.X + Margin.Left * PointWidth;
            var y0 = box.Min.Y + Margin.Top * PointWidth;
            var x1 = box.Max.X - Margin.Right * PointWidth;
            var y1 = box.Max.Y - Margin.Bottom * PointWidth;
            if (x0 > x1) x0 = x1 = (x0 + x1) * 0.5f;
            if (y0 > y1) y0 = y1 = (y0 + y1) * 0.5f;
            return new Box2(x0, y0, x1, y1);
        }
    }
    
    protected virtual Box2 ContentBox
    {
        get
        {
            var box = BoundaryBox;
            var x0 = box.Min.X + (BorderWidth + Padding.Left) * PointWidth;
            var y0 = box.Min.Y + (BorderWidth + Padding.Top) * PointWidth;
            var x1 = box.Max.X - (BorderWidth + Padding.Right) * PointWidth;
            var y1 = box.Max.Y - (BorderWidth + Padding.Bottom) * PointWidth;
            if (x0 > x1) x0 = x1 = (x0 + x1) * 0.5f;
            if (y0 > y1) y0 = y1 = (y0 + y1) * 0.5f;
            return new Box2(x0, y0, x1, y1);
        }
    }

    internal void Render(DocumentDrawer.DocumentProcessor processor)
    {
        if (!Enabled) return;
        OnRender(processor);
        Children.ForEach(child => child.Render(processor));
    }
    internal void Load(DocumentDrawer.DocumentProcessor processor)
    {
        OnLoad(processor);
        Children.ForEach(child =>
        {
            child.Parent = this;
            child.Load(processor);
        });
    }
    internal void Close(DocumentDrawer.DocumentProcessor processor)
    {
        OnClose(processor);
        Children.ForEach(child => child.Close(processor));
    }
    protected virtual void OnLoad(DocumentDrawer.DocumentProcessor processor) {}
    protected virtual void OnClose(DocumentDrawer.DocumentProcessor processor) {}

    protected virtual void OnRender(DocumentDrawer.DocumentProcessor processor) => 
        processor.DrawRect(BoundaryBox, Background);

    internal void ApplyStyles(IEnumerable<StyleProperties> styles, IDictionary<string, string> variables)
    {
        foreach (var style in styles)
            style.Apply(this, variables);
        Style?.Apply(this, variables);
    }

    public abstract UIElement CloneElement();
    public object Clone() => CloneElement();
}