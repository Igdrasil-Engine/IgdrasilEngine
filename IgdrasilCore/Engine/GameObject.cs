namespace IgdrasilEngine.Engine;

public class GameObject
{
    public Guid GUID { get; set; }

    public GameObject()
    {
        GUID = GUID = Guid.NewGuid();
    }
    public GameObject(Guid GUID)
    {
        this.GUID = GUID;
    }

    protected bool Equals(GameObject other)
    {
        return GUID.Equals(other.GUID);
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        return obj.GetType() == GetType() && Equals((GameObject)obj);
    }

    public override int GetHashCode()
    {
        return GUID.GetHashCode();
    }

    public override string ToString()
    {
        return $"{{{GetType().Name} {GUID}}}";
    }
    
    public static bool operator ==(GameObject? left, GameObject? right) => Equals(left, right);
    public static bool operator !=(GameObject? left, GameObject? right) => !(left == right);
}