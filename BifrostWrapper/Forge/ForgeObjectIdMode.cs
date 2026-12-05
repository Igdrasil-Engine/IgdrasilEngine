namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Controls whether meshes of an entity share a surface identity.</summary>
public enum ForgeObjectIdMode
{
    /// <summary>All meshes with the entity GUID share one ID.</summary>
    Entity,
    /// <summary>Each (entity GUID, mesh index) pair has its own ID.</summary>
    EntityMesh
}
