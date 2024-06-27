using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Core.Interfaces;
using IgdrasilEngine.Engine.Graphics.Interfaces;

namespace IgdrasilEngine.Engine.ECS;

public abstract class System : GameObject
{
    [SerializableField] public bool IsActive = true;
    
    [SerializableField] public bool IsParallelStart { get; private set; }
    [SerializableField] public bool IsParallelUpdate { get; private set; }
    [SerializableField] public bool IsParallelEnd { get; private set; }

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
    public virtual void Render(Entity entity, IRenderContext context) {}
    public virtual void Update(Entity entity, float deltaTime) {}
    public virtual void End(Entity entity) {}
}