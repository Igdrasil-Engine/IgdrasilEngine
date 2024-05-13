using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.StateProcessors;
using ECS_Component = IgdrasilEngine.Engine.ECS.Component;

namespace IgdrasilEngine.Engine.Render.Components;

public class CameraState : ECS_Component
{
    
    [EditInInspector] public RenderContext? Context;
    
}