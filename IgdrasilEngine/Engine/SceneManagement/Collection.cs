using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;

namespace IgdrasilEngine.Engine.SceneManagement;

public class Collection : GameObject
{
    [SerializableField] [EditInInspector] public bool ExecuteParentSystems;
    [SerializableField] [EditInInspector] public readonly Dictionary<string, Collection> Collections = new();
    
    [SerializableField] [EditInInspector] public readonly List<Entity> Entities = new();
    [SerializableField] [EditInInspector] public readonly List<ECS.System> Systems = new();
    
    private readonly Dictionary<(Entity, ECS.System), bool> _status = new();

    public Collection(bool executeParentSystems = true)
    {
        ExecuteParentSystems = executeParentSystems;
    }
    
    public void Start()
    {
        foreach (var system in Systems)
            ExecuteForAllEntities(
                entity => 
                {
                    var tuple = new ValueTuple<Entity, ECS.System>(entity, system);
                    if (_status.TryGetValue(tuple, out var value) && value) return;
                    _status[tuple] = true;
                    system.Start(entity);
                    _status[tuple] = false;
                }, 
                system.IsParallelStart, false);
    }

    public void Update(float delta)
    {
        foreach (var system in Systems)
            ExecuteForAllEntities(
                entity =>
                {
                    var tuple = new ValueTuple<Entity, ECS.System>(entity, system);
                    if (_status.TryGetValue(tuple, out var value) && value) return;
                    _status[tuple] = true;
                    system.Update(entity, delta);
                    _status[tuple] = false;
                },
                system.IsParallelUpdate, false);
    }
    public void Render(IRenderContext context, Viewport viewport, float delta)
    {
        foreach (var system in Systems)
            ExecuteForAllEntities(
                entity => system.Render(entity, context, viewport, delta), 
                false, true);
    }
    public void End()
    {
        foreach (var system in Systems)
            ExecuteForAllEntities(
                entity => system.End(entity), 
                system.IsParallelEnd, false);
    }

    private void ExecuteForAllEntities(Action<Entity> action, bool isParallel, bool alwaysForChild)
    {
        if (isParallel)
        {
            Entities.AsParallel().ForAll(action);
            Collections.Values.AsParallel()
                .Where(collection => alwaysForChild || collection.ExecuteParentSystems)
                .ForAll(collection => collection.ExecuteForAllEntities(action, isParallel, alwaysForChild));
        }
        else
        {
            Entities.ForEach(action);
            foreach (var collection in Collections.Values.Where(collection =>
                         alwaysForChild || collection.ExecuteParentSystems))
                collection.ExecuteForAllEntities(action, isParallel, alwaysForChild);
        }
    }
}