using System.Collections;
using System.Globalization;
using System.Reflection;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.IO.Containing;

public class Container
{
    public const BindingFlags Flag = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    private readonly Dictionary<object, Content> _otc = new();
    private readonly Dictionary<Content, object> _cto = new();
    private readonly Dictionary<Guid, Content> _gtc = new();
    private readonly List<Content> _order = new();
    public Guid? AddContent(object? obj)
    {
        return obj switch
        {
            ISerialiable serializable => AddContent(serializable),
            _ => AddObjectContent(obj)
        };
    }
    private Guid? AddObjectContent(object? obj)
    {
        switch (obj)
        {
            case null:
                return null;
            default:
            {
                if (_otc.TryGetValue(obj, out var content))
                    return content.GUID;
                Guid guid;
                if (obj is GameObject gameObject)
                    guid = gameObject.GUID;
                else guid = Guid.NewGuid();
                return AddContent(SerializeClass(obj, guid));
            }
        }
    }
    public Guid AddContent(ISerialiable serialiable)
    {
        if (_otc.TryGetValue(serialiable, out var content))
            return content.GUID;
        content = serialiable.Serialize(this);
        Link(content, serialiable);
        return AddContent(content);
    }

    public Guid AddContent(Content content)
    {
        _order.Add(content);
        _gtc[content.GUID] = content;
        return content.GUID;
    }

    public bool Link(Content content, object from)
    {
        if (!_otc.TryAdd(from, content)) return false;
        _cto[content] = from;
        return true;
    }

    public Content SerializeClass(object obj, Guid guid)
    {
        var content = new Content(obj.GetType(), guid);
        if (!Link(content, obj)) return _otc[obj];
        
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
            case Color4<Rgba> value:
                content.Data.Add("R", value.X.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("G", value.Y.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("B", value.Z.ToString(CultureInfo.InvariantCulture));
                content.Data.Add("A", value.W.ToString(CultureInfo.InvariantCulture));
                return content;
            case IEnumerable enumerable:
                var index = 0;
                foreach (var o in enumerable)
                {
                    var type = o.GetType();

                    if (type.Name.StartsWith("KeyValuePair"))
                    {
                        var keyValue = type.GetProperty("Key", Flag)!.GetValue(o);
                        var key = keyValue switch
                        {
                            null => "null",
                            IConvertible convertible => convertible.ToString(CultureInfo.InvariantCulture),
                            Type t => t.AssemblyQualifiedName!,
                            _ => AddContent(keyValue)!.Value.ToString()
                        };
                        SerializeField(content,
                            type.GetProperty("Value", Flag)!.GetValue(o),
                            key);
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
        return _gtc[guid];
    }
    public object GetObjectByGUID(Guid guid)
    {
        return GetObjectByContent(GetContentByGUID(guid));
    }
    public Content GetContentByObject(object obj)
    {
        return _otc[obj];
    }
    public object GetObjectByContent(Content content)
    {
        return _cto[content];
    }
    
    public IEnumerable<Content> GetContent()
    {
        return _order;
    }
    public IEnumerable<object> GetObjects()
    {
        return _otc.Keys;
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