using System.Collections.Concurrent;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Runtime;
using IgdrasilEngine.Engine.Runtime.Tasks;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.SceneManagement;

public class Collection : GameObject
{
    [SerializableField] [ShowInInspector] public bool ExecuteParentSystems;
    [SerializableField] [ShowInInspector] public readonly Dictionary<string, Collection> Collections = new();
    
    [SerializableField] [ShowInInspector] public readonly List<Entity> Entities = new();
    [SerializableField] [ShowInInspector] public readonly List<ECS.System> Systems = new();
    
    private readonly ConcurrentDictionary<(Entity, ECS.System), bool> _status = new();

    protected internal Collection() { }

    public Collection(bool executeParentSystems = true)
    {
        ExecuteParentSystems = executeParentSystems;
    }

    public void Start()
    {
        foreach (var system in Systems)
            ExecuteForAllEntities(
                entity => TaskManager.AddTask(() =>
                {
                    var tuple = new ValueTuple<Entity, ECS.System>(entity, system);
                    if (_status.TryGetValue(tuple, out var value) && value) return;
                    _status[tuple] = true;
                    system.Start(entity);
                    _status[tuple] = false;
                }, true), false);
        
        foreach (var entity in Entities)
            entity.StartScene();
        
        foreach (var (_, collection) in Collections) 
            collection.Start();
    }

    public void Update(float delta)
    {
        foreach (var system in Systems)
            ExecuteForAllEntities(
                entity => TaskManager.AddTask(() => {
                    var tuple = new ValueTuple<Entity, ECS.System>(entity, system);
                    if (_status.TryGetValue(tuple, out var value) && value) return;
                    _status[tuple] = true;
                    system.Update(entity, delta);
                    _status[tuple] = false;
                }, true), false);
        foreach (var (_, collection) in Collections)
            collection.Update(delta);
    }

    public void Render(PriorityQueue<(Entity, ECS.System, RenderData), float> renderOrder)
    {
        foreach (var system in Systems)
            ExecuteForAllEntities(
                entity => TaskManager.AddRenderTask(() =>
                {
                    var data = entity.GetComponents<RenderData>();
                    if (data == null) return;
                    foreach (var component in data)
                    {
                        var renderData = (RenderData)component;
                        renderOrder.Enqueue((entity, system, renderData), -renderData.ZIndex);
                    }
                }), true);
        foreach (var (_, collection) in Collections)
            collection.Render(renderOrder);
    }

    public void End()
    {
        foreach (var system in Systems)
            ExecuteForAllEntities(entity => TaskManager.AddTask(() => system.End(entity), true), false);
        
        foreach (var entity in Entities)
            entity.EndScene();
        
        foreach (var (_, collection) in Collections)
            collection.End();
    }

    private void ExecuteForAllEntities(Action<Entity> action, bool alwaysForChild)
    {
        Entities.ForEach(action.Invoke);
        
        foreach (var (key, collection) in Collections.Where(pair => alwaysForChild || pair.Value.ExecuteParentSystems))
            collection.ExecuteForAllEntities(action, alwaysForChild);
    }
}