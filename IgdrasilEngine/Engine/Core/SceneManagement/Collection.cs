using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Core.ECS;
using IgdrasilEngine.Engine.Core.Events;
using SFML.Graphics;

namespace IgdrasilEngine.Engine.Core.SceneManagement;

public class Collection
{
    [EditInInspector] public bool ExecuteParentSystems = true;
    [EditInInspector] public readonly Dictionary<string, Collection> Collections = new();
    
    [EditInInspector] public readonly List<Entity> Entities = new();
    [EditInInspector] public readonly List<Core.ECS.System> Systems = new();
    
    private readonly Dictionary<(Entity, Core.ECS.System), (bool, long)> _status = new();
    
    public void Start()
    {
        foreach (var system in Systems.Where(system => system.IsActive))
            Execute(system, system.Start);
        
        foreach (var collection in Collections.Values)
            collection.Start();
    }


    public void End()
    {
        foreach (var system in Systems.Where(system => system.IsActive))
            Execute(system, system.End);
        
        foreach (var collection in Collections.Values)
            collection.End();
    }

    public void Render(RenderTarget target)
    {
        foreach (var system in Systems.Where(system => system.IsActive))
            RenderSystem(system, target);
        
        foreach (var collection in Collections.Values)
            collection.Render(target);
    }
    public void Update()
    {
        foreach (var system in Systems.Where(system => system.IsActive))
            UpdateSystem(system);
        
        foreach (var collection in Collections.Values)
            collection.Update();
    }
    
    
    private void UpdateSystem(ECS.System system)
    {
        if (system.IsParallelStart)
        {
            foreach (var entity in Entities.Where(entity => entity.IsActive))
            {
                var key = (entity, system);
                var data = _status.GetValueOrDefault(key, (true, DateTime.Now.Ticks));
                if (!data.Item1) continue;
                ThreadPool.QueueUserWorkItem(_ =>
                {  
                    var time = DateTime.Now.Ticks;
                    var dt = (time - data.Item2) * 1E-07F;
                    _status[key] = (false, time);
                    system.Update(entity, dt);
                    _status[key] = (true, time);
                });
            }
        }
        else
            foreach (var entity in Entities.Where(entity => entity.IsActive))
                system.Update(entity, IgdrasilEngine.DeltaTime());

        foreach (var collection in Collections.Values.Where(collection => collection.ExecuteParentSystems))
            collection.UpdateSystem(system);
    }
    

    private void RenderSystem(ECS.System system, RenderTarget target)
    {
        foreach (var entity in Entities.Where(entity => entity.IsActive))
            system.Render(entity, target);

        foreach (var collection in Collections.Values.Where(collection => collection.ExecuteParentSystems))
            collection.RenderSystem(system, target);
    }
    private void Execute(ECS.System system, GameAction<Entity> action)
    {
        if (system.IsParallelStart)
        {
            foreach (var entity in Entities.Where(entity => entity.IsActive))
            {
                var key = (entity, system);
                if (!_status.GetValueOrDefault(key, (true, DateTime.Now.Ticks)).Item1) continue;
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    var time = DateTime.Now.Ticks;
                    _status[key] = (false, time);
                    action(entity);
                    _status[key] = (true, time);
                });
            }
        }
        else
            foreach (var entity in Entities.Where(entity => entity.IsActive))
                action(entity);

        foreach (var collection in Collections.Values.Where(collection => collection.ExecuteParentSystems))
            collection.Execute(system, action);
    }
}