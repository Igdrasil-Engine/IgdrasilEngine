namespace IgdrasilEngine.Engine.IO;

using Container;

public static class ContainerIO
{
    public static void Save(string path, IContainerSerializer serializer, UniversalObjectContainer container)
    {
        File.WriteAllBytes(path, serializer.Serialize(container));
    }
    public static UniversalObjectContainer? Load(string path, IContainerSerializer serializer)
    {
        return serializer.Deserialize(File.ReadAllBytes(path));
    }
}