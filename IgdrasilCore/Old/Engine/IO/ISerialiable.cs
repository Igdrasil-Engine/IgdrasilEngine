using IgdrasilEngine.Engine.IO.Containing;

namespace IgdrasilEngine.Engine.IO;

public interface ISerialiable
{
    public Content Serialize(Container container);
    public object Deserialize(Content data, Container container);
}