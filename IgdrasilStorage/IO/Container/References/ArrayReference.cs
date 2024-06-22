namespace IgdrasilEngine.Engine.IO.Container.References;

public class ArrayReference : Reference
{
    public List<Reference> References { get; }

    public ArrayReference(List<Reference> references)
    {
        References = references;
    }

    public ArrayReference() : this(new List<Reference>()) { }

    public object Get(Func<Guid, object> deserialize)
    {
        return References.Select(reference => reference.Get(deserialize)).ToList();
    }
}