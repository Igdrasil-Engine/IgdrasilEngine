namespace IgdrasilEngine.Engine.IO.Container;

public class ContainerDataBlock
{
    public Guid GUID { get; private set; }
    public Dictionary<string, Reference> References { get; } = new();

    public ContainerDataBlock(Guid guid)
    {
        GUID = guid;
    }
}