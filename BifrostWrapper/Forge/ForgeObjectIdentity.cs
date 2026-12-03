namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Lossless CPU identity behind a compact GPU Object ID. MeshIndex is -1 for whole-entity identity.</summary>
/// <param name="EntityGuid">Persistent entity GUID.</param>
/// <param name="MeshIndex">Stable mesh index or -1 for all meshes.</param>
public readonly record struct ForgeObjectIdentity(Guid EntityGuid, int MeshIndex);
