using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Perspective view. Supply IgdrasilMath column-vector matrices; the interop layer packs native storage.</summary>
public sealed record ForgeView
{
    /// <summary>World-to-view transform in IgdrasilMath column-vector convention.</summary>
    public FMatrix4x4 View { get; init; } = FMatrix4x4.Identity;
    /// <summary>Vertical field of view in radians.</summary>
    public float VerticalFieldOfView { get; init; } = 50 * MathF.PI / 180;
    public float NearPlane { get; init; } = 0.1f;
    public float FarPlane { get; init; } = 100;
    public FVector4 ClearColor { get; init; } = new(0.015f, 0.02f, 0.035f, 1);
}
