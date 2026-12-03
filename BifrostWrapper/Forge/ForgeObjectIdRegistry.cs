namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Maps complete identities to nonzero uint IDs without hashing them into a smaller key. IDs are never reused during this registry's lifetime.</summary>
public sealed class ForgeObjectIdRegistry
{
    private readonly Dictionary<ForgeObjectIdentity,uint> _ids = [];
    private readonly Dictionary<uint,ForgeObjectIdentity> _identities = [];
    private uint _lastId;
    /// <summary>Returns the same compact ID for the same key. Zero is reserved for background/unidentified draws.</summary>
    /// <param name="entityGuid">Nonempty entity GUID.</param>
    /// <param name="meshIndex">Nonnegative stable mesh index.</param>
    /// <param name="mode">Whether the mesh index contributes to identity.</param>
    /// <returns>A collision-free ID within this registry.</returns>
    public uint GetOrCreate(Guid entityGuid, int meshIndex = 0, ForgeObjectIdMode mode = ForgeObjectIdMode.Entity)
    {
        if (entityGuid == Guid.Empty) throw new ArgumentException("Object identity requires a nonempty entity GUID.",nameof(entityGuid));
        if (meshIndex < 0) throw new ArgumentOutOfRangeException(nameof(meshIndex));
        if (!Enum.IsDefined(mode)) throw new ArgumentOutOfRangeException(nameof(mode));
        var key = new ForgeObjectIdentity(entityGuid,mode == ForgeObjectIdMode.Entity ? -1 : meshIndex);
        if (_ids.TryGetValue(key,out var existing)) return existing;
        if (_lastId == uint.MaxValue) throw new InvalidOperationException("Object ID space exhausted; IDs cannot be reused safely.");
        var id = ++_lastId; _ids.Add(key,id); _identities.Add(id,key); return id;
    }
    /// <summary>Resolves readback/picking IDs to the complete entity and mesh identity.</summary>
    public bool TryResolve(uint id, out ForgeObjectIdentity identity) => _identities.TryGetValue(id,out identity);
}
