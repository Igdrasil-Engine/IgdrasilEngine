using System.Globalization;
using System.Runtime.CompilerServices;
using IgdrasilEngine.Editor.Attributes;
using static System.Text.Encoding;

namespace IgdrasilEngine.Engine.IO.Container;
using References;

public class UniversalObjectContainer
{
    private readonly Dictionary<Guid, ContainerDataBlock> _blocks = new();

    public void Add(ContainerDataBlock block)
    {
        _blocks.Add(block.GUID, block);
    }
    public void Remove(Guid uuid)
    {
        _blocks.Remove(uuid);
    }
    public ContainerDataBlock this[Guid guid] => _blocks[guid];
    public int Length => _blocks.Count;
    public IEnumerable<Guid> GUIDs => _blocks.Keys;

    public void Serialize<T>(T value) where T : GameObject
    {
        Serialize(value.GUID, value);
    }
    public void Serialize<T>(Guid guid, T value)
    {
        var blocks = new Dictionary<object, ContainerDataBlock>();
        Serialize(typeof(T), guid, value, blocks);
        blocks.Clear();
    }
    public void Serialize(Guid guid, object value)
    {
        var blocks = new Dictionary<object, ContainerDataBlock>();
        Serialize(value.GetType(), guid, value, blocks);
        blocks.Clear();
    }
    public void Serialize(Type type, Guid guid, object value, IDictionary<object, ContainerDataBlock> blocks)
    {
        var block = new ContainerDataBlock(guid);
        blocks.Add(value, block);
        foreach (var info in type.GetFields())
        {
            if (!Attribute.IsDefined(info, typeof(SerializableFieldAttribute))) continue;
            SerializeField(block, info.Name, info.GetValue(value), blocks);
        }
        foreach (var info in type.GetProperties())
        {
            if (!Attribute.IsDefined(info, typeof(SerializableFieldAttribute))) continue;
            SerializeField(block, info.Name, info.GetValue(value), blocks);
        }
        _blocks.Add(guid, block);
    }

    private void SerializeField(ContainerDataBlock block, string fieldName, object? fieldValue, 
        IDictionary<object, ContainerDataBlock> blocks)
    {
        if (fieldValue != null && blocks.TryGetValue(fieldValue, out var b))
        {
            block.References.Add(fieldName, new LinkReference(b.GUID));
            return;
        }


        switch (fieldValue)
        {
            case int value:
                block.References.Add(fieldName, new SignedNumberReference(value));
                break;
            case long value:
                block.References.Add(fieldName, new SignedNumberReference(value));
                break;
            
            case uint value:
                block.References.Add(fieldName, new UnsignedNumberReference(value));
                break;
            case ulong value:
                block.References.Add(fieldName, new UnsignedNumberReference(value));
                break;
            
            case float value:
                block.References.Add(fieldName, new RealNumberReference(value));
                break;
            case double value:
                block.References.Add(fieldName, new RealNumberReference(value));
                break;

            
            case IConvertible value:
                block.References.Add(fieldName, new StringReference(value.ToString(CultureInfo.InvariantCulture)));
                break;
            case GameObject value:
                var reference1 = new LinkReference(value.GUID);
                block.References.Add(fieldName, reference1);
                
                Serialize(value.GetType(), value.GUID, value, blocks);
                break;
            case null:
                block.References.Add(fieldName, new NullReference());
                break;
            default:
                var guid = Guid.NewGuid();
                var reference2 = new LinkReference(guid);
                block.References.Add(fieldName, reference2);
                
                Serialize(fieldValue.GetType(), guid, fieldValue, blocks);
                break;
        }
    }

    public T Deserialize<T>(Guid guid)
    {
        var dictionary = new Dictionary<Guid, object>();
        var value = (T) Deserialize(typeof(T), guid, dictionary);
        dictionary.Clear();
        return value;
    }
    private object Deserialize(Type type, Guid guid, IDictionary<Guid, object> objects)
    {
        if (objects.TryGetValue(guid, out var obj)) return obj;
        var block = this[guid];
        obj = RuntimeHelpers.GetUninitializedObject(type);
        if (obj is GameObject gameObject) gameObject.GUID = guid;
        
        objects.Add(guid, obj);
        foreach (var info in type.GetFields())
        {
            if (!Attribute.IsDefined(info, typeof(SerializableFieldAttribute))) continue;
            info.SetValue(obj, block.References[info.Name].Get(g => 
                Deserialize(info.FieldType, g, objects)));
            
        }
        foreach (var info in type.GetProperties())
        {
            if (!Attribute.IsDefined(info, typeof(SerializableFieldAttribute))) continue;
            info.SetValue(obj, block.References[info.Name].Get(g => 
                Deserialize(info.PropertyType, g, objects)));
        }
        return obj;
    }

    public string ToString(IContainerSerializer serializer)
    {
        return Default.GetString(serializer.Serialize(this));
    }
}