using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.ECS;

public abstract class Component : GameObject
{
    [SerializableField] public abstract Entity? Entity { get; internal set; }
    
    [SerializableField] public GameEvent<Component> OnChange { get; init; } = new();
}