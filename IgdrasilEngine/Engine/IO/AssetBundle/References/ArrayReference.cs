using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.IO.AssetBundle.References;

public class ArrayReference : IReference
{
    [SerializableField] public List<IReference> References { get; }

    public ArrayReference(List<IReference> references)
    {
        References = references;
    }

    public ArrayReference() : this(new List<IReference>()) { }

    public object? Get(Type type, Func<Guid, object> deserialize)
    {
        if (type.IsArray)
        {
            var array = References.Select(reference => reference.Get(type.GetElementType()!, deserialize)).ToArray();
            var wrappedArray = Array.CreateInstance(type.GetElementType()!, array.Length);
            array.CopyTo(wrappedArray, 0);
            return wrappedArray;
        }

        if (typeof(IList).IsAssignableFrom(type))
        {
            var list = (IList?)Activator.CreateInstance(type, true);
            foreach (var o in References.Select(reference => 
                         reference.Get(type.GenericTypeArguments[0], deserialize)))
                list?.Add(o);
            return list;
        }

        if (typeof(IDictionary).IsAssignableFrom(type))
        {
            var t = typeof(KeyValuePair<,>).MakeGenericType(type.GenericTypeArguments);
            var dictionary = (IDictionary?)Activator.CreateInstance(type, true);
            References.ForEach(reference =>
            {
                var obj = reference.Get(t, deserialize);
                var key = obj?.GetType().GetField("key", MemberType.AllInstance)?.GetValue(obj);
                var value = obj?.GetType().GetField("value", MemberType.AllInstance)?.GetValue(obj);
                dictionary?.Add(key, value);
            });
            return dictionary;
        }

        return null;
    }

    protected bool Equals(ArrayReference other)
    {
        return References.Equals(other.References);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((ArrayReference)obj);
    }

    public override int GetHashCode()
    {
        return References.GetHashCode();
    }
}