using System.Collections;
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
                if (OtC.TryGetValue(obj, out var content))
                    return content.GUID;
                Guid guid;
                if (obj is GameObject gameObject)
                    guid = gameObject.GUID;
                else guid = Guid.NewGuid();
                return AddContent(SerializeClass(obj, guid), obj);
            }
        }
    }
    public Guid AddContent(ISerialiable serialiable)
    {
        if (OtC.TryGetValue(serialiable, out var content))
            return content.GUID;
        content = serialiable.Serialize(this);
        Link(content, serialiable);
        return AddContent(content, serialiable);
    }

    public Guid AddContent(Content content, object from)
    {
        if (CtG.TryGetValue(content, out var value))
            return value;
        // Link(content, from);
        
        GtC[content.GUID] = content;
        CtG[content] = content.GUID;
        return content.GUID;
    }

    private bool Link(Content content, object from)
    {
        if (!OtC.TryAdd(from, content)) return false;
        CtO[content] = from;
        return true;
    }

    private Content SerializeClass(object obj, Guid guid)
    {
        var content = new Content(obj.GetType(), guid);
        if (!Link(content, obj)) return OtC[obj];
        
        switch (obj)
        {
            case Vector2h value:
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                return content;
            case Vector2 value:
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                return content;
            case Vector2d value:
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                return content;
            case Vector2i value:
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                return content;

            case Vector3h value:
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Z", value.Z.ToString(CultureInfo.InvariantCulture));
                return content;
            case Vector3 value:
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Z", value.Z.ToString(CultureInfo.InvariantCulture));
                return content;
            case Vector3d value:
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Z", value.Z.ToString(CultureInfo.InvariantCulture));
                return content;
            case Vector3i value:
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Z", value.Z.ToString(CultureInfo.InvariantCulture));
                return content;

            case Vector4h value:
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Z", value.Z.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("W", value.W.ToString(CultureInfo.InvariantCulture));
                return content;
            case Vector4 value:
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Z", value.Z.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("W", value.W.ToString(CultureInfo.InvariantCulture));
                return content;
            case Vector4d value:
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Z", value.Z.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("W", value.W.ToString(CultureInfo.InvariantCulture));
                return content;
            case Vector4i value:
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Z", value.Z.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("W", value.W.ToString(CultureInfo.InvariantCulture));
                return content;

            case Quaternion value:
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Z", value.Z.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("W", value.W.ToString(CultureInfo.InvariantCulture));
                return content;
            case Quaterniond value:
                content.Data.Add("X", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Y", value.Y.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("Z", value.Z.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("W", value.W.ToString(CultureInfo.InvariantCulture));
                return content;
            case Color4 value:
                content.Data.Add("R", value.R.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("G", value.G.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("B", value.B.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("A", value.A.ToString(CultureInfo.InvariantCulture));
                return content;
            case IEnumerable enumerable:
                var index = 0;
                foreach (var o in enumerable)
                {
                    var type = o.GetType();

                    if (type.Name.StartsWith("KeyValuePair"))
                    {
                        SerializeField(content,
                            type.GetProperty("Value", Flag)!.GetValue(o),
                            type.GetProperty("Key", Flag)!.GetValue(o)!.ToString()!);
                        continue;
                    }

                    SerializeField(content, o, index.ToString());
                    index++;
                }
                return content;
            default:

                foreach (var field in obj.GetType().GetFields(Flag).Where(info =>
                             Attribute.IsDefined(info, typeof(SerializableField))))
                {
                    var value = field.GetValue(obj);
                    SerializeField(content, value, field.Name);
                }

                foreach (var field in obj.GetType().GetProperties(Flag).Where(info =>
                             Attribute.IsDefined(info, typeof(SerializableField))))
                {
                    var value = field.GetValue(obj);
                    SerializeField(content, value, field.Name);
                }

                return content;
        }
    }
    private void SerializeField(Content content, object? obj, string name)
    {
        switch (obj)
        {
            case null:
                content.Links.Add(name, null);
                break;
            case IConvertible value:
                content.Data.Add(name, value.ToString(CultureInfo.InvariantCulture));
                break;
            default:
                content.Links.Add(name, AddContent(obj));
                break;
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