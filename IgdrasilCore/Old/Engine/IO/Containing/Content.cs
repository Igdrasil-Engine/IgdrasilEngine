namespace IgdrasilEngine.Engine.IO.Containing;

public class Content
{
    public readonly Guid GUID;
    public readonly Type Type;
    public readonly Dictionary<string, string> Data = new();
    public readonly Dictionary<string, Guid?> Links = new();

    public Content(Type type, Guid guid)
    {
        Type = type;
        GUID = guid;
    }
}