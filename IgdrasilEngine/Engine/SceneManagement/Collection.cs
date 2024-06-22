using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;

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
        
    }

    public void Update()
    {
        
    }
    public void End()
    {
        
    }
}