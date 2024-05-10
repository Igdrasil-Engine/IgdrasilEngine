using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.SceneManagement;
using SFML.Graphics;
using SFML.System;
using Transform = IgdrasilEngine.Engine.Objects.Components.Transform;

namespace IgdrasilEngine.Engine.Render.Systems;

public class Camera : ECS.System
{
    public override void Update(Entity entity, float deltaTime)
    {
        var state = entity.GetFirstComponent<CameraState>();
        if (state == null) return;
        var transform = entity.GetFirstComponent<Transform>();
        if (transform == null) return;
        
        if (SceneManager.Current == null) return;
        var target = state.Context.Target;
        if (target == null) return;

        var scale = transform.GlobalScale;
        var size = new Vector2f(
            scale.X,
            scale.Y * target.Size.Y / target.Size.X
        ) * 10;
        var view = new View(new FloatRect(-size.X, -size.Y, 2 * size.X, 2 * size.Y));
        view.Move(transform.GlobalPosition);
        view.Rotate(transform.GlobalRotation);
        target.SetView(view);
        target.Clear();
        SceneManager.Current.Render(target);
    }
}