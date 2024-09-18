using System.Collections;
using IgdrasilEngine.Engine.IO.Container;

namespace IgdrasilEngine.Engine.IO.AssetBundle.References;

public class ArrayReference : Reference
{
    public List<Reference> References { get; }

    public ArrayReference(List<Reference> references)
    {
        References = references;
    }

    public ArrayReference() : this(new List<Reference>()) { }

    public object? Get(Type type, Func<Guid, object> deserialize)
    {
        if (type.IsArray)
        {
            var array = References.Select(reference => reference.Get(type.GetElementType()!, deserialize)).ToArray();
            var wrappedArray = Array.CreateInstance(type.GetElementType()!, array.Length);
            array.CopyTo(wrappedArray, 0);
            return wrappedArray;
        }

        if (type.IsAssignableFrom(typeof(IList)))
        {
            return References.Select(reference => reference.Get(type.GenericTypeArguments[0], deserialize)).ToList();
        }

        if (type.IsAssignableFrom(typeof(ISet<>)))
        {
            return References.Select(reference => reference.Get(type.GenericTypeArguments[0], deserialize)).ToHashSet();
        }

        return null;
    }
}