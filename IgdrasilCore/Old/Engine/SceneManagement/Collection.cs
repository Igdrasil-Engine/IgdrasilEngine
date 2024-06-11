using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Events;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.StateProcessors;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.Render.Components;

namespace IgdrasilEngine.Engine.SceneManagement;

public class Collection : GameObject
{
    [SerializableField] [EditInInspector] public bool ExecuteParentSystems;
    [SerializableField] [EditInInspector] public readonly Dictionary<string, Collection> Collections = new();
    
    [SerializableField] [EditInInspector] public readonly List<Entity> Entities = new();
    [SerializableField] [EditInInspector] public readonly List<ECS.System> Systems = new();
    
    private readonly Dictionary<(Entity, ECS.System), (bool, long)> _status = new();

    public Collection(bool executeParentSystems = true)
    {
        ExecuteParentSystems = executeParentSystems;
    }
    

    public void Start()
    {
        Entities.ForEach(entity => entity.StartScene());
        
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
        
        Entities.ForEach(entity => entity.EndScene());
    }

    [Obsolete("Unstable rendering priority")]
    public void Render(RenderContext context)
    {
        foreach (var system in Systems.Where(system => system.IsActive))
            RenderSystem(system, context);
        
        foreach (var collection in Collections.Values)
            collection.Render(context);
    }

    public void AddRenderTasks(PriorityQueue<RenderTask, DrawableData> tasks)
    {
        foreach (var system in Systems.Where(system => system.IsActive))
        {
            foreach (var entity in Entities.Where(entity => entity.IsActive))
            {
                var drawable = entity.GetFirstComponent<DrawableData>();
                if (drawable == null) continue;
                tasks.Enqueue(new RenderTask(entity, system), drawable);
            }

            foreach (var collection in Collections.Values.Where(collection => collection.ExecuteParentSystems))
                collection.AddRenderTasksForSystem(tasks, system);
        }
        
        foreach (var collection in Collections.Values)
            collection.AddRenderTasks(tasks);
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
    

    private void RenderSystem(ECS.System system, RenderContext context)
    {
        foreach (var entity in Entities.Where(entity => entity.IsActive))
            system.Render(entity, context);

        foreach (var collection in Collections.Values.Where(collection => collection.ExecuteParentSystems))
            collection.RenderSystem(system, context);
    }

    private void AddRenderTasksForSystem(PriorityQueue<RenderTask, DrawableData> tasks, ECS.System system)
    {
        foreach (var entity in Entities.Where(entity => entity.IsActive))
        {
            var drawable = entity.GetFirstComponent<DrawableData>();
            if (drawable == null) continue;
            tasks.Enqueue(new RenderTask(entity, system), drawable);
        }

        foreach (var collection in Collections.Values.Where(collection => collection.ExecuteParentSystems))
            collection.AddRenderTasksForSystem(tasks, system);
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