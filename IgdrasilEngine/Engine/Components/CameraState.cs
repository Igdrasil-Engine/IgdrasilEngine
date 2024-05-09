using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics;
using SFML.Graphics;
using Component = IgdrasilEngine.Engine.ECS.Component;
using ECS_Component = IgdrasilEngine.Engine.ECS.Component;

namespace IgdrasilEngine.Engine.Components;

public class CameraState : ECS_Component
{
    
    [EditInInspector] public RenderContext Context;
    
}