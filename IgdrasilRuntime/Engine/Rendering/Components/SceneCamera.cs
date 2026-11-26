using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Rendering.Components;

/// <summary>A perspective screen camera looking down local -Z, using its entity's world transform.</summary>
[Serializable, LimitCount]
public sealed class SceneCamera : Component
{
    /// <summary>Whether the camera can be selected.</summary>
    [SerializableField] public bool IsActive = true;
    /// <summary>Highest priority wins; equal priorities retain traversal order.</summary>
    [SerializableField] public int Priority;
    /// <summary>Vertical field of view in radians.</summary>
    [SerializableField] public float VerticalFieldOfView = 50 * MathF.PI / 180;
    /// <summary>Positive near clipping distance.</summary>
    [SerializableField] public float NearPlane = 0.1f;
    /// <summary>Far clipping distance, greater than NearPlane.</summary>
    [SerializableField] public float FarPlane = 100;
    /// <summary>Linear clear colour for the camera.</summary>
    [SerializableField] public FVector4 BackgroundColor = new(0.015f, 0.02f, 0.035f, 1);
}
