using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Core.ECS;
using SFML.Graphics;

namespace IgdrasilEngine.Engine.Components.Render;

public class DrawableData : Component
{
    [EditInInspector] public Drawable Drawable;
    [EditInInspector] public RenderStates RenderStates;
}