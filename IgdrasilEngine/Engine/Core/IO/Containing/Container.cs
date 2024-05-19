using System.Collections;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.IO.Containing;

public class Container
{
    public const BindingFlags Flag = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    private readonly Dictionary<object, Content> OtC = new();
    private readonly Dictionary<Content, object> CtO = new();
    private readonly Dictionary<Guid, Content> GtC = new();
    private readonly Dictionary<Content, Guid> CtG = new();

    public Container()
    {
    }

    public Guid? AddContent(object? obj)
    {
        switch (obj)
        {
            case null:
                return null;
            case ISerialiable serialiable:
                return AddContent(serialiable);
            default:
            {
                var content = SerializeField(obj);
                return content == null ? null : AddContent(content, obj);
            }
        }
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

    private Content SerializeFields(object obj, Guid guid)
    {
        var type = obj.GetType();
        var content = new Content(type, guid);
        foreach (var field in type.GetFields(Flag).Where(info =>
                     Attribute.IsDefined(info, typeof(SerializableField))))
        {
            var value = field.GetValue(obj);
            if (value == null)
                throw new UnreachableException("WTF???");
            content.Links.Add(field.Name, AddContent(value));
        }
        foreach (var field in type.GetProperties(Flag).Where(info =>
                     Attribute.IsDefined(info, typeof(SerializableField))))
        {
            var value = field.GetValue(obj);
            if (value == null)
                throw new UnreachableException("WTF???");
            var c = SerializeField(value);
            if (c != null) content.Links.Add(field.Name, AddContent(value));
        }
        
        return content;
    }
    private Content? SerializeField(object? obj)
    {
        Content content;
        switch (obj)
        {
            case null:
                return null;
            case Vector2h value:
                content = new Content(obj.GetType(), Guid.NewGuid());
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                return content;
            case Vector2 value:
                content = new Content(obj.GetType(), Guid.NewGuid());
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                return content;
            case Vector2d value:
                content = new Content(obj.GetType(), Guid.NewGuid());
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                return content;
            case Vector2i value:
                content = new Content(obj.GetType(), Guid.NewGuid());
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                return content;
            
            case Vector3h value:
                content = new Content(obj.GetType(), Guid.NewGuid());
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Z", value.Z.ToString(CultureInfo.InvariantCulture));
                return content;
            case Vector3 value:
                content = new Content(obj.GetType(), Guid.NewGuid());
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Z", value.Z.ToString(CultureInfo.InvariantCulture));
                return content;
            case Vector3d value:
                content = new Content(obj.GetType(), Guid.NewGuid());
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Z", value.Z.ToString(CultureInfo.InvariantCulture));
                return content;
            case Vector3i value:
                content = new Content(obj.GetType(), Guid.NewGuid());
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Z", value.Z.ToString(CultureInfo.InvariantCulture));
                return content;
            
            case Vector4h value:
                content = new Content(obj.GetType(), Guid.NewGuid());
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Z", value.Z.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("W", value.W.ToString(CultureInfo.InvariantCulture));
                return content;
            case Vector4 value:
                content = new Content(obj.GetType(), Guid.NewGuid());
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Z", value.Z.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("W", value.W.ToString(CultureInfo.InvariantCulture));
                return content;
            case Vector4d value:
                content = new Content(obj.GetType(), Guid.NewGuid());
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Z", value.Z.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("W", value.W.ToString(CultureInfo.InvariantCulture));
                return content;
            case Vector4i value:
                content = new Content(obj.GetType(), Guid.NewGuid());
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Z", value.Z.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("W", value.W.ToString(CultureInfo.InvariantCulture));
                return content;
            
            case Quaternion value:
                content = new Content(obj.GetType(), Guid.NewGuid());
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Z", value.Z.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("W", value.W.ToString(CultureInfo.InvariantCulture));
                return content;
            case Quaterniond value:
                content = new Content(obj.GetType(), Guid.NewGuid());
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Z", value.Z.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("W", value.W.ToString(CultureInfo.InvariantCulture));
                return content;
            case Color4 value:
                content = new Content(obj.GetType(), Guid.NewGuid());
                content.Data.Add("R", value.R.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("G", value.G.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("B", value.B.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("A", value.A.ToString(CultureInfo.InvariantCulture));
                return content;
            case IEnumerable enumerable:
                content = new Content(obj.GetType(), Guid.NewGuid());
                var index = 0;
                foreach (var o in enumerable)
                {
                    var type = o.GetType();
                    if (type.Name.StartsWith("KeyValuePair"))
                    {
                        content.Links.Add(
                            type.GetProperty("Key", Flag)!.GetValue(o)!.ToString()!,
                            AddContent(type.GetProperty("Value", Flag)!.GetValue(o))
                        );
                        continue;
                    }

                    content.Links.Add(index.ToString(), AddContent(o));
                    index++;
                }
                return content;
            
            case GameObject gameObject:
                return SerializeFields(gameObject, gameObject.GUID);
            
            case IConvertible value:
                content = new Content(obj.GetType(), Guid.NewGuid());
                content.Data.Add("m_value", value.ToString(CultureInfo.InvariantCulture));
                return content;
            default:
                return SerializeFields(obj, Guid.NewGuid());
        }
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