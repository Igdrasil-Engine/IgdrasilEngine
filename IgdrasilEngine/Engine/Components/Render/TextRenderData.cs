using IgdrasilEngine.Editor.Attributes;
using SFML.Graphics;
using SFML.System;

namespace IgdrasilEngine.Engine.Components.Render;

public class TextRenderData : DrawableData
{
    [EditInInspector] public string Text = "";
    [EditInInspector] public uint Size;
    [EditInInspector] public Color Color = Color.White;
    [EditInInspector] public Font Font;
    [EditInInspector] public Text.Styles Style;
    [Space]
    [EditInInspector] public float OutlineThickness;
    [EditInInspector] public Color OutlineColor;
    
    private readonly Text _text = new();
    
    private void UpdateFont()
    {
        _text.Font = Font;
        _text.DisplayedString = Text;
        _text.CharacterSize = Size;
        _text.Style = Style;
        _text.FillColor = Color;
        _text.OutlineThickness = OutlineThickness;
        _text.OutlineColor = OutlineColor;
    }
    public override Drawable GetDrawable()
    {
        UpdateFont();
        return _text;
    }

    public override Vector2f GetDrawableSize()
    {
        UpdateFont();
        var size = _text.GetGlobalBounds();
        return new Vector2f(
            size.Width * _text.Scale.X,
            size.Height * _text.Scale.Y
        );
    }
}