using System.Collections.Concurrent;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Runtime.Task;
using IgdrasilEngine.Engine.Runtime.Task.Tasks;
using IgdrasilEngine.Engine.Transformables;
using IgdrasilEngine.Engine.Utils.Listenable;

namespace IgdrasilEngine.Engine.SceneManagement;

/// <summary>
/// Коллекция сущностей и систем ECS для управления ими в сцене
/// </summary>
public class Collection : GameObject
{
    /// <summary>
    /// Выполнять ли системы родительской коллекции для сущностей этой коллекции
    /// </summary>
    [SerializableField] [ShowInInspector] public bool ExecuteParentSystems;
    /// <summary>
    /// Вложенные коллекции
    /// </summary>
    [SerializableField] public readonly ListenableDictionary<string, Collection> Collections = [];
    
    /// <summary>
    /// Сущности в этой коллекции
    /// </summary>
    [SerializableField] public readonly ListenableList<Entity> Entities = [];
    /// <summary>
    /// Системы в этой коллекции
    /// </summary>
    [SerializableField] public readonly ListenableList<ECS.System> Systems = [];
    /// <summary>
    /// Статус выполнения систем для сущностей (чтобы избежать многократного вызова)
    /// </summary>
    private readonly ConcurrentDictionary<(Entity, ECS.System), bool> _status = new();
    private readonly HashSet<ECS.System> _startedSystems = [];
    private readonly ConcurrentDictionary<Entity, byte> _startedEntities = new();
    private readonly List<ECS.System> _inheritedSystems = [];
    private bool _started;
    private bool _entitiesInitialized;
    private Func<ECS.System, bool>? _systemFilter;
    /// <summary>
    /// Создает коллекцию
    /// </summary>
    protected internal Collection() { }
    /// <summary>
    /// Создает коллекцию
    /// </summary>
    /// <param name="executeParentSystems">Выполнять ли системы родительской коллекции для сущностей этой коллекции</param>
    public Collection(bool executeParentSystems = true) => ExecuteParentSystems = executeParentSystems;

    /// <summary>
    /// Запускает коллекцию и все ее системы и сущности
    /// </summary>
    public void Start() => Start([], null);

    /// <summary>Starts the collection with a host policy selecting which systems may execute.</summary>
    /// <param name="systemFilter">Lifecycle/update policy, inherited by child collections; null permits all systems.</param>
    public void Start(Func<ECS.System, bool>? systemFilter) => Start([], systemFilter);

    private void Start(IReadOnlyCollection<ECS.System> inheritedSystems, Func<ECS.System, bool>? systemFilter)
    {
        if (_started)
            return;

        _started = true;
        _systemFilter = systemFilter;
        SetInheritedSystems(inheritedSystems);

        StartCurrentSystems();
        TaskManager.WaitAll();
        Systems.AddOnChangedListener(StartSystem);

        StartCurrentEntities();
        _entitiesInitialized = true;
        Entities.AddOnChangedListener(AddEntity);
        Entities.AddOnRemovedListener(RemoveEntity);

        StartCurrentCollections();
        Collections.AddOnChangedListener(AddCollection);
    }
    /// <summary>
    /// Обновляет коллекцию и все ее системы и сущности
    /// </summary>
    /// <param name="delta">Время, прошедшее с последнего обновления</param>
    public void Update(float delta)
    {
        foreach (var system in Systems)
        {
            if (!system.IsActive || !CanExecute(system)) continue;
            var systemUpdateTask = new SimpleTask(
                () => system.OnUpdateScene(delta),
                () => true,
                () => false,
                true)
            {
                Name = $"System.OnUpdateScene ({system.GetType().Name})",
                Category = TaskCategory.General,
                Priority = TaskPriority.Normal
            };
            TaskManager.AddTask(systemUpdateTask);
            
            ExecuteForAllEntities(
                entity =>
                {
                    if (!entity.IsActive) return;
                    var entityUpdateTask = new SimpleTask(
                        () =>
                        {
                            var tuple = new ValueTuple<Entity, ECS.System>(entity, system);
                            if (_status.TryGetValue(tuple, out var value) && value) return;
                            _status[tuple] = true;
                            system.OnUpdate(entity, delta);
                            _status[tuple] = false;
                        },
                        () => true,
                        () => false,
                        true)
                    {
                        Name = $"Entity.OnUpdate ({entity.Name ?? "unnamed"}, {system.GetType().Name})",
                        Category = TaskCategory.General,
                        Priority = TaskPriority.Normal
                    };
                    TaskManager.AddTask(entityUpdateTask);
                }, false);
        }

        foreach (var (_, collection) in Collections)
            collection.Update(delta);
    }
    /// <summary>
    /// Завершает коллекцию и все ее системы и сущности
    /// </summary>
    public void End()
    {
        Systems.RemoveOnChangedListener(StartSystem);
        Entities.RemoveOnChangedListener(AddEntity);
        Entities.RemoveOnRemovedListener(RemoveEntity);
        Collections.RemoveOnChangedListener(AddCollection);
        foreach (var system in Systems)
        {
            if (!_startedSystems.Contains(system)) continue;
            ExecuteForAllEntities(
                entity =>
                {
                    var entityEndTask = new SimpleTask(
                        () => system.OnEnd(entity),
                        () => true,
                        () => false,
                        true)
                    {
                        Category = TaskCategory.General,
                        Priority = TaskPriority.High
                    };
                    TaskManager.AddTask(entityEndTask);
                }, false);
            
            var systemEndTask = new SimpleTask(
                () => system.OnEndScene(),
                () => true,
                () => false,
                true)
            {
                Category = TaskCategory.General,
                Priority = TaskPriority.High
            };
            TaskManager.AddTask(systemEndTask);
        }

        foreach (var entity in Entities)
        {
            entity.OnComponentAdded -= AddTransformMount;
            entity.OnComponentRemoved -= RemoveTransformMount;
            foreach (var transform in entity.GetComponents<FTransform3D>())
                SceneManager.Current?.TransformBuffer.Remove(transform);
        }
        
        foreach (var (_, collection) in Collections)
            collection.End();

        _started = false;
        _entitiesInitialized = false;
        _startedSystems.Clear();
        _startedEntities.Clear();
        _inheritedSystems.Clear();
        _systemFilter = null;
    }

    private void StartCurrentSystems()
    {
        foreach (var system in Systems)
            StartSystem(system);
    }

    private void StartSystem(ECS.System system)
    {
        if (!_started || !CanExecute(system) || !_startedSystems.Add(system))
            return;

        var systemStartTask = new SimpleTask(
            () =>
            {
                system.OnStartScene();

                if (_entitiesInitialized)
                    foreach (var entity in Entities)
                        CreateEntityStartTask(entity, system);

                foreach (var (_, collection) in Collections.Where(pair => pair.Value.ExecuteParentSystems))
                    collection.RegisterInheritedSystem(system);
            },
            () => true,
            () => false,
            true)
        {
            Name = $"System.OnStartScene ({system.GetType().Name})",
            Category = TaskCategory.General,
            Priority = TaskPriority.High
        };
        TaskManager.AddTask(systemStartTask);
    }

    private void RegisterInheritedSystem(ECS.System system)
    {
        if (!CanExecute(system)) return;
        if (_inheritedSystems.Contains(system))
            return;

        _inheritedSystems.Add(system);
        if (_started)
            foreach (var entity in Entities)
                CreateEntityStartTask(entity, system);

        foreach (var (_, collection) in Collections.Where(pair => pair.Value.ExecuteParentSystems))
            collection.RegisterInheritedSystem(system);
    }

    private void StartCurrentEntities()
    {
        foreach (var entity in Entities)
            AddEntity(entity);
    }

    private void StartCurrentCollections()
    {
        foreach (var pair in Collections)
            AddCollection(pair);
    }

    private void AddCollection(KeyValuePair<string, Collection> pair)
    {
        if (!_started)
            return;

        var childInheritedSystems = pair.Value.ExecuteParentSystems
            ? GetEffectiveSystems().ToArray()
            : [];
        pair.Value.Start(childInheritedSystems, _systemFilter);
    }

    private void AddEntity(Entity entity)
    {
        if (!_started || !Entities.Contains(entity) || !_startedEntities.TryAdd(entity, 0))
            return;

        foreach (var transform in entity.GetComponents<FTransform3D>())
            SceneManager.Current?.TransformBuffer.Add(transform);
        entity.OnComponentAdded += AddTransformMount;
        entity.OnComponentRemoved += RemoveTransformMount;
        foreach (var system in GetEffectiveSystems())
            CreateEntityStartTask(entity, system);
    }

    private void RemoveEntity(Entity entity)
    {
        if (!_started || Entities.Contains(entity) || !_startedEntities.TryRemove(entity, out _)) return;
        entity.OnComponentAdded -= AddTransformMount;
        entity.OnComponentRemoved -= RemoveTransformMount;
        foreach (var transform in entity.GetComponents<FTransform3D>())
            SceneManager.Current?.TransformBuffer.Remove(transform);
        foreach (var key in _status.Keys.Where(key => ReferenceEquals(key.Item1, entity)).ToArray())
            _status.TryRemove(key, out _);
        foreach (var system in GetEffectiveSystems())
            TaskManager.AddTask(new SimpleTask(() => system.OnEnd(entity), () => true, () => false, true)
            { Name = $"Entity.OnEnd ({entity.Name ?? "unnamed"}, {system.GetType().Name})", Category = TaskCategory.General, Priority = TaskPriority.High });
    }

    private void CreateEntityStartTask(Entity entity, ECS.System system)
    {
        var entityStartTask = new SimpleTask(
            () =>
            {
                if (!_started || !_startedEntities.ContainsKey(entity)) return;
                var tuple = new ValueTuple<Entity, ECS.System>(entity, system);
                if (_status.TryGetValue(tuple, out var value) && value) return;
                _status[tuple] = true;
                system.OnStart(entity);
                _status[tuple] = false;
            },
            () => true,
            () => false,
            true)
        {
            Name = $"Entity.OnStart ({entity.Name ?? "unnamed"}, {system.GetType().Name})",
            Category = TaskCategory.General,
            Priority = TaskPriority.High
        };
        TaskManager.AddTask(entityStartTask);
    }

    private void SetInheritedSystems(IEnumerable<ECS.System> systems)
    {
        _inheritedSystems.Clear();
        foreach (var system in systems)
            if (!_inheritedSystems.Contains(system))
                _inheritedSystems.Add(system);
    }

    private IEnumerable<ECS.System> GetEffectiveSystems()
    {
        foreach (var system in _inheritedSystems)
            if (CanExecute(system)) yield return system;

        foreach (var system in Systems)
            if (CanExecute(system) && !_inheritedSystems.Contains(system))
                yield return system;
    }

    private bool CanExecute(ECS.System system) => _systemFilter?.Invoke(system) ?? true;

    /// <summary>
    /// Выполняет действие для всех сущностей в этой коллекции и вложенных коллекциях
    /// </summary>
    /// <param name="action">Действие, которое нужно выполнить для каждой сущности</param>
    /// <param name="alwaysForChild">Если true, действие будет выполнено для всех вложенных коллекций независимо от их настроек</param>
    private void ExecuteForAllEntities(Action<Entity> action, bool alwaysForChild)
    {
        Entities.ForEach(action.Invoke);
        
        foreach (var (key, collection) in Collections.Where(pair => alwaysForChild || pair.Value.ExecuteParentSystems))
            collection.ExecuteForAllEntities(action, alwaysForChild);
    }
    /// <summary>
    /// Добавляет Transform в буфер трансформов сцены при добавлении компонента
    /// </summary>
    /// <param name="component">Компонент, который был добавлен</param>
    private static void AddTransformMount(Component component)
    {
        if (component is FTransform3D transform)
            SceneManager.Current?.TransformBuffer.Add(transform);
    }
    /// <summary>
    /// Удаляет Transform из буфера трансформов сцены при удалении компонента
    /// </summary>
    /// <param name="component">Компонент, который был удален</param>
    private static void RemoveTransformMount(Component component)
    {
        if (component is FTransform3D transform)
            SceneManager.Current?.TransformBuffer.Remove(transform);
    }
}
