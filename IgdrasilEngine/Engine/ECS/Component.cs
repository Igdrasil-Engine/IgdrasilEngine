namespace IgdrasilEngine.Engine.ECS;

public abstract class Component : GameObject
{
    public abstract Entity? Entity { get; internal set; }
}