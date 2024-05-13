using System.Drawing;
using System.Net.Mime;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Structures;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Render.Components;

// public class TextRenderData : DrawableData
// {
//     [EditInInspector] public string Text = "";
//     [EditInInspector] public uint Size;
//     [EditInInspector] public Color Color = Color.White;
//     [EditInInspector] public Font Font;
//     [EditInInspector] public Styles Style;
//     [Space]
//     [EditInInspector] public float OutlineThickness;
//     [EditInInspector] public Color OutlineColor;
//     
//     private readonly MediaTypeNames.Text _text = new();
//     
//     private void UpdateFont()
//     {
//         _text.Font = Font;
//         _text.DisplayedString = Text;
//         _text.CharacterSize = Size;
//         _text.Style = Style;
//         _text.FillColor = Color;
//         _text.OutlineThickness = OutlineThickness;
//         _text.OutlineColor = OutlineColor;
//     }
//     public override IDrawable GetDrawable()
//     {
//         UpdateFont();
//         return _text;
//     }
//     
//     public override Box2 GetDrawableSize()
//     {
//         UpdateFont();
//         var size = _text.GetGlobalBounds();
//         return new Box2(0, 0,
//             size.Width * _text.Scale.X,
//             size.Height * _text.Scale.Y
//         );
//     }
// }