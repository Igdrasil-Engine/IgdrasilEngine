using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.ECS;

public abstract class Component : GameObject
{
    [SerializableField] public virtual Entity? Entity { get; protected internal set; }
    
    [SerializableField] public GameEvent<Component> OnChange { get; protected set; } = new();
}