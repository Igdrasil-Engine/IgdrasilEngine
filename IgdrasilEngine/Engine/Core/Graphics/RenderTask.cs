using IgdrasilEngine.Engine.Components.Render;
using IgdrasilEngine.Engine.ECS;

namespace IgdrasilEngine.Engine.Graphics;

public class RenderTask
{
    public readonly Entity Entity;
    public readonly ECS.System System;

    public RenderTask(Entity entity, ECS.System system)
    {
        Entity = entity;
        System = system;
    }
}