using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
// using IgdrasilEngine.Engine.Graphics.Structures;
// using IgdrasilEngine.Engine.Render.Components;

namespace IgdrasilEngine.Engine.ECS;

public abstract class System : GameObject
{
    [SerializableField, ShowInInspector] public bool IsActive = true;
    
    public virtual void OnStart(Entity entity) {}
    // public virtual void OnRender(Entity entity, RenderData data, Viewport viewport, float delta) {}
    public virtual void OnUpdate(Entity entity, float deltaTime) {}
    public virtual void OnEnd(Entity entity) {}
    public virtual void OnStartScene() {}
    public virtual void OnUpdateScene(float deltaTime) {}
    public virtual void OnEndScene() {}
}