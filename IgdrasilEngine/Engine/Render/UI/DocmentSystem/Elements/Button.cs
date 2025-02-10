using System.Xml.Serialization;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Input;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Render.UI.Components;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem.Attributes;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Render.UI.DocmentSystem.Elements;

[XmlRoot("button")]
public class Button : UIElement
{
    public override string ElementName => "button";

    [XmlText]
    public string? Content { get; set; }

    [XmlAttribute("onclick")]
    public string? OnClick { get; set; }

    [XmlIgnore]
    private string? _action;

    [XmlAttribute("action")]
    public string? Action
    {
        get => _action;
        set
        {
            RemoveCall(InputSystem.ActiveInputSystem);
            _action = value;
            AddCall(InputSystem.ActiveInputSystem);
        }
    }

    private GameEvent _onClick = new();

    protected override void OnLoad(DocumentDrawer.DocumentProcessor processor)
    {
        AddCall(InputSystem.ActiveInputSystem);
        InputSystem.InputSystemChangingStarted += RemoveCall;
        InputSystem.InputSystemChangingCompleted += AddCall;
        if (OnClick != null)
            processor.AddEvent(OnClick, _onClick);
        else 
            for (var i = 0; !processor.AddEvent($"button_{i}", _onClick); i++) {}
    }

    private void AddCall(InputSystem? system)
    {
        if (system == null || Action == null) return;
        if (system.TryGet<Vector2>(Action, out var action))
            action.Performed += Click;
    }

    private void RemoveCall(InputSystem? system)
    {
        if (system == null || Action == null) return;
        if (system.TryGet<Vector2>(Action, out var action))
            action.Performed -= Click;
    }

    private void Click(IInputDevice? device, Vector2 pos)
    {
        var box = BoundaryBox;
        if (pos.X < box.Min.X) return;
        if (pos.X > box.Max.X) return;
        if (pos.Y < box.Min.Y) return;
        if (pos.Y > box.Max.Y) return;
        _onClick.Invoke();
    }

    protected override void OnClose(DocumentDrawer.DocumentProcessor processor) => 
        RemoveCall(InputSystem.ActiveInputSystem);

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
            
            Content = Content
        };
}