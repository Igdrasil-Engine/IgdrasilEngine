namespace IgdrasilEngine.Engine.IO.Containing;

public class Container
{
    private readonly Dictionary<object, Content> OtC = new();
    private readonly Dictionary<Content, object> CtO = new();
    private readonly Dictionary<Guid, Content> GtC = new();
    private readonly Dictionary<Content, Guid> CtG = new();

    public Guid AddContent(object obj)
    {
        if (obj is ISerialiable serialiable)
            return AddContent(serialiable);
        return Guid.Empty;
    }
    public Guid AddContent(ISerialiable serialiable)
    {
        return AddContent(serialiable.Serialize(this), serialiable);
    }

    public Guid AddContent(Content content, object from)
    {
        if (CtG.TryGetValue(content, out var value) || !OtC.TryAdd(from, content))
            return value;
        CtO[content] = from;
        
        GtC[content.GUID] = content;
        CtG[content] = content.GUID;
        return content.GUID;
    }

    public Content GetContentByGUID(Guid guid)
    {
        return GtC[guid];
    }
    public object GetObjectByGUID(Guid guid)
    {
        return CtO[GetContentByGUID(guid)];
    }
    
    public IEnumerable<Content> GetContent()
    {
        return OtC.Values;
    }
    public IEnumerable<object> GetObjects()
    {
        return OtC.Keys;
    }

    public void Save(string file, IFileFormat<Container> format)
    {
        format.Save(file, this);
    }
    public static Container Load(string file, IFileFormat<Container> format)
    {
        return format.Load(file);
    }
}