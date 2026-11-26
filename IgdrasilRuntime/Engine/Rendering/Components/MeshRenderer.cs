using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;

namespace IgdrasilEngine.Engine.Rendering.Components;

/// <summary>Connects an entity's FTransform3D to shared Forge resources. The component does not own the resources.</summary>
[Serializable]
public sealed class MeshRenderer : Component
{
    /// <summary>Uploaded mesh; null leaves the component unbound until resource loading completes.</summary>
    [NonSerialized] public ForgeMesh? Mesh;
    /// <summary>Material from the same Forge context as the mesh.</summary>
    [NonSerialized] public ForgeMaterial? Material;
    /// <summary>Serializable mesh key resolved through the active Forge asset cache.</summary>
    [SerializableField] public string? MeshAsset;
    /// <summary>Serializable material key resolved through the active Forge asset cache.</summary>
    [SerializableField] public string? MaterialAsset;
    /// <summary>Whether this component contributes draws.</summary>
    [SerializableField] public bool IsVisible = true;
}
