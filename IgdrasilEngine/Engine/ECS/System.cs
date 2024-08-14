using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics.Structures;

namespace IgdrasilEngine.Engine.ECS;

public abstract class System : GameObject
{
    [SerializableField] public bool IsActive = true;


    public virtual void Start(Entity entity) {}
    public virtual void Render(Entity entity, Viewport viewport, float delta) {}
    public virtual void Update(Entity entity, float deltaTime) {}
    public virtual void End(Entity entity) {}
}