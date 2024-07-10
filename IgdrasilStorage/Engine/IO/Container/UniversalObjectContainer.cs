using System.Buffers.Text;
using System.Collections;
using System.Globalization;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Utils;
using static System.Text.Encoding;
using Convert = System.Convert;

namespace IgdrasilEngine.Engine.IO.Container;
using References;

public class UniversalObjectContainer
{
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

    private readonly Dictionary<Guid, ContainerDataBlock> _blocks = new();

    public bool Add(ContainerDataBlock block)
    {
        return _blocks.TryAdd(block.GUID, block);
    }
    public bool Remove(Guid uuid)
    {
        return _blocks.Remove(uuid);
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
        foreach (var info in type.GetFields(Flags))
        {
            if (!Attribute.IsDefined(info, typeof(SerializableFieldAttribute))) continue;
            var attribute = info.GetCustomAttribute<SerializableFieldAttribute>()!;
            block.References.Add(
                attribute.Name ?? info.Name,
                GenerateReference(info.GetValue(value), blocks)
            );
        }

        foreach (var info in type.GetProperties(Flags))
        {
            if (!Attribute.IsDefined(info, typeof(SerializableFieldAttribute))) continue;
            var attribute = info.GetCustomAttribute<SerializableFieldAttribute>()!;
            block.References.Add(
                attribute.Name ?? info.Name,
                GenerateReference(info.GetValue(value), blocks)
            );
        }
        Add(block);
    }

    private Reference GenerateReference(object? obj, IDictionary<object, ContainerDataBlock> blocks)
    {
        if (obj != null && blocks.TryGetValue(obj, out var b))
            return new LinkReference(b.GUID);
        
        return obj switch
        {
            null => new NullReference(),
            sbyte value => new SignedNumberReference(value),
            short value => new SignedNumberReference(value),
            int value => new SignedNumberReference(value),
            long value => new SignedNumberReference(value),
            
            byte value => new SignedNumberReference(value),
            ushort value => new UnsignedNumberReference(value),
            uint value => new UnsignedNumberReference(value),
            ulong value => new UnsignedNumberReference(value),
            
            float value => new RealNumberReference(value),
            double value => new RealNumberReference(value),
            Enum @enum => new StringReference(@enum.ToString()),
            
            byte[] value => new StringReference(Convert.ToBase64String(
                Compression.Compress(value, CompressionLevel.Optimal))),
            IConvertible value => new StringReference(value.ToString(CultureInfo.InvariantCulture)),
            IEnumerable value => GenerateArrayReference(value, blocks),
            GameObject value => GenerateLinkReference(value, blocks, value.GUID),
            _ => GenerateLinkReference(obj, blocks, Guid.NewGuid())
        };
    }

    private ArrayReference GenerateArrayReference(IEnumerable value,
        IDictionary<object, ContainerDataBlock> blocks)
    {
        var reference = new ArrayReference();
        foreach (var obj in value)
            reference.References.Add(GenerateReference(obj, blocks));
        
        return reference;
    }

    private Reference GenerateLinkReference(object fieldValue, 
        IDictionary<object, ContainerDataBlock> blocks, Guid guid)
    {
        var reference = new LinkReference(guid);
        Serialize(fieldValue.GetType(), guid, fieldValue, blocks);
        return reference; 
    }

    public T Deserialize<T>(Guid guid)
    {
        var dictionary = new Dictionary<Guid, object>();
        var value = (T) Deserialize(typeof(T), guid, dictionary);
        dictionary.Clear();
        return value;
    }
    public object Deserialize(Guid guid, Type type)
    {
        var dictionary = new Dictionary<Guid, object>();
        var value = Deserialize(type, guid, dictionary);
        dictionary.Clear();
        return value;
    }
    private object Deserialize(Type type, Guid guid, IDictionary<Guid, object> objects)
    {
        if (objects.TryGetValue(guid, out var obj)) return obj;
        var block = this[guid];
        try {
            obj = Activator.CreateInstance(type);
        }catch (MissingMethodException) {
            obj = RuntimeHelpers.GetUninitializedObject(type);
        }

        if (obj is GameObject gameObject) gameObject.GUID = guid;
        
        objects.Add(guid, obj);
        foreach (var info in type.GetFields(Flags))
        {
            if (!Attribute.IsDefined(info, typeof(SerializableFieldAttribute))) continue;
            var attribute = info.GetCustomAttribute<SerializableFieldAttribute>()!;
            
            var o = block.References[attribute.Name ?? info.Name]
                .Get(info.FieldType, g => Deserialize(info.FieldType, g, objects));
            try {
                info.SetValue(obj, o);
            } catch (Exception) {
                info.SetValue(obj, Convert.ChangeType(o, info.FieldType));
            }
        }
        foreach (var info in type.GetProperties(Flags))
        {
            if (!Attribute.IsDefined(info, typeof(SerializableFieldAttribute))) continue;
            var attribute = info.GetCustomAttribute<SerializableFieldAttribute>()!;
            var o = block.References[attribute.Name ?? info.Name]
                .Get(info.PropertyType, g => Deserialize(info.PropertyType, g, objects));
            try {
                info.SetValue(obj, o);
            } catch (Exception) {
                info.SetValue(obj, Convert.ChangeType(0, info.PropertyType));
            }
        }
        return obj;
    }

    public string ToString(IContainerSerializer serializer)
    {
        return Default.GetString(serializer.Serialize(this));
    }
}