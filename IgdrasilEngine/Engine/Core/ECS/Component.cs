using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.Containing;

namespace IgdrasilEngine.Engine.ECS;

public abstract class Component : GameObject, ISerialiable
{
    public abstract Content Serialize(Container container);
    public abstract object Deserialize(Content data, Container container);
}