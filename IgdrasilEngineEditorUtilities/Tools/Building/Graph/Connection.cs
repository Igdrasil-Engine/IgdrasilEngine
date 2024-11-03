namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph;

public class Connection(Guid fromId, int fromPort, Guid toId, int toPort)
{
    public Guid FromId { get; } = fromId;
    public int FromPort { get; } = fromPort;

    public Guid ToId { get; } = toId;
    public int ToPort { get; } = toPort;

    protected bool Equals(Connection other)
    {
        return FromId.Equals(other.FromId) 
               && FromPort == other.FromPort 
               && ToId.Equals(other.ToId) 
               && ToPort == other.ToPort;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Connection)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(FromId, FromPort, ToId, ToPort);
    }
}