using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.StateProcessors;

namespace IgdrasilEngine.Engine.ECS;

public abstract class System : GameObject
{
    public bool IsActive = true;
    
    public bool IsParallelStart { get; private set; }
    public bool IsParallelUpdate { get; private set; }
    public bool IsParallelEnd { get; private set; }

    protected System(
        bool parallelStart = false, 
        bool parallelEnd = false, 
        bool parallelUpdate = false)
    {
        IsParallelStart = parallelStart;
        IsParallelEnd = parallelEnd;
        IsParallelUpdate = parallelUpdate;
    }
    
    
    public virtual void Start(Entity entity) {}
    public virtual void Render(Entity entity, RenderContext context) {}
    public virtual void Update(Entity entity, float deltaTime) {}
    public virtual void End(Entity entity) {}
}