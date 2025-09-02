using System.Collections.Concurrent;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Render.Systems;
using IgdrasilEngine.Engine.Runtime.Task;

namespace IgdrasilEngine.Engine.SceneManagement;

public class Collection : GameObject
{
    [SerializableField] [ShowInInspector] public bool ExecuteParentSystems;
    [SerializableField] public readonly Dictionary<string, Collection> Collections = new();
    
    [SerializableField] public readonly List<Entity> Entities = [];
    [SerializableField] public readonly List<ECS.System> Systems = [];
    
    private readonly ConcurrentDictionary<(Entity, ECS.System), bool> _status = new();

    protected internal Collection() { }

    public Collection(bool executeParentSystems = true)
    {
        ExecuteParentSystems = executeParentSystems;
    }

    public void Start()
    {
        foreach (var system in Systems)
        {
            TaskManager.AddTask(() => system.OnStartScene(), true);
            ExecuteForAllEntities(
                entity => TaskManager.AddTask(() =>
                {
                    var tuple = new ValueTuple<Entity, ECS.System>(entity, system);
                    if (_status.TryGetValue(tuple, out var value) && value) return;
                    _status[tuple] = true;
                    system.OnStart(entity);
                    _status[tuple] = false;
                }, true), false);
        }

        foreach (var entity in Entities)
        {
            foreach (var transform in entity.GetComponents<Transform>())
                SceneManager.Current?.TransformBuffer.OptimizedAdd(transform);
            entity.OnComponentAdded += AddTransformMount;
            entity.OnComponentRemoved += RemoveTransformMount;
        }
        
        foreach (var (_, collection) in Collections) 
            collection.Start();
    }

    public void Update(float delta)
    {
        foreach (var system in Systems)
        {
            TaskManager.AddTask(() => system.OnUpdateScene(delta), true);
            ExecuteForAllEntities(
                entity => TaskManager.AddTask(() =>
                {
                    var tuple = new ValueTuple<Entity, ECS.System>(entity, system);
                    if (_status.TryGetValue(tuple, out var value) && value) return;
                    _status[tuple] = true;
                    system.OnUpdate(entity, delta);
                    _status[tuple] = false;
                }, true), false);
        }

        foreach (var (_, collection) in Collections)
            collection.Update(delta);
    }

    public void LoadRenderQueue(
        Func<Transform, float> orderingFunction,  
        Queue<(Entity, Renderer, RenderData)> defaultRenderOrder,
        PriorityQueue<(Entity, Renderer, RenderData), float> transparencyRenderOrder
    )
    {
        foreach (var system in Systems)
            if (system is Renderer renderer)
                ExecuteForAllEntities(
                    entity => TaskManager.AddRenderTask(() => {
                        var transform = entity.GetComponent<Transform>();
                        if (transform == null) return;
                        foreach (var renderData in entity.GetComponents<RenderData>())
                        {
                            var entityRenderData = (entity, renderer, renderData);
                            switch (renderData.Layer)
                            {
                                case RenderLayer.Transparent:
                                    transparencyRenderOrder.Enqueue(entityRenderData, orderingFunction(transform));
                                    break;
                                case RenderLayer.Default:
                                default:
                                    defaultRenderOrder.Enqueue(entityRenderData);
                                    break;
                            }
                        }

                    }), true);
        foreach (var (_, collection) in Collections)
            collection.LoadRenderQueue(orderingFunction, defaultRenderOrder, transparencyRenderOrder);
    }

    public void End()
    {
        foreach (var system in Systems)
        {
            ExecuteForAllEntities(entity => TaskManager.AddTask(() => system.OnEnd(entity), true), false);
            TaskManager.AddTask(() => system.OnEndScene(),true);
        }

        foreach (var entity in Entities)
        {
            entity.OnComponentAdded -= AddTransformMount;
            entity.OnComponentRemoved -= RemoveTransformMount;
            foreach (var transform in entity.GetComponents<Transform>())
                SceneManager.Current?.TransformBuffer.Remove(transform);
        }
        
        foreach (var (_, collection) in Collections)
            collection.End();
    }

    private void ExecuteForAllEntities(Action<Entity> action, bool alwaysForChild)
    {
        Entities.ForEach(action.Invoke);
        
        foreach (var (key, collection) in Collections.Where(pair => alwaysForChild || pair.Value.ExecuteParentSystems))
            collection.ExecuteForAllEntities(action, alwaysForChild);
    }

    private static void AddTransformMount(Component component)
    {
        if (component is Transform transform)
            SceneManager.Current?.TransformBuffer.OptimizedAdd(transform);
    }

    private static void RemoveTransformMount(Component component)
    {
        if (component is Transform transform)
            SceneManager.Current?.TransformBuffer.Remove(transform);
    }
}