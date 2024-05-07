using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Core.Graphics;
using SFML.Graphics;
using Component = IgdrasilEngine.Engine.Core.ECS.Component;

namespace IgdrasilEngine.Engine.Components;

public class CameraState : Component
{
    
    [EditInInspector] public RenderContext Context;
    
}