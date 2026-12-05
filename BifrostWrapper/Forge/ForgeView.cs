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

    /// <summary>Builds the native Forge perspective projection: column vectors, negative camera Z, flipped Y and depth in [0,1].</summary>
    /// <param name="width">Positive width of the depth-producing render target.</param>
    /// <param name="height">Positive height of that render target.</param>
    /// <returns>The same mathematical projection used by the native pass for these dimensions.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Dimensions or camera parameters are invalid or cannot produce a finite projection.</exception>
    public FMatrix4x4 GetProjection(uint width, uint height)
    {
        if (width == 0) throw new ArgumentOutOfRangeException(nameof(width));
        if (height == 0) throw new ArgumentOutOfRangeException(nameof(height));
        if (!float.IsFinite(VerticalFieldOfView) || VerticalFieldOfView <= 0 || VerticalFieldOfView >= MathF.PI)
            throw new ArgumentOutOfRangeException(nameof(VerticalFieldOfView));
        if (!float.IsFinite(NearPlane) || NearPlane <= 0) throw new ArgumentOutOfRangeException(nameof(NearPlane));
        if (!float.IsFinite(FarPlane) || FarPlane <= NearPlane) throw new ArgumentOutOfRangeException(nameof(FarPlane));

        // Keep operation order consistent with native detail::CameraUniforms::From.
        var f = 1f / MathF.Tan(VerticalFieldOfView / 2f);
        var x = f * (float)height / width;
        var y = -f;
        var depth = FarPlane / (NearPlane - FarPlane);
        var offset = FarPlane * NearPlane / (NearPlane - FarPlane);
        if (!float.IsFinite(x) || !float.IsFinite(y) || x == 0 || y == 0)
            throw new ArgumentOutOfRangeException(nameof(VerticalFieldOfView),"Field of view and target dimensions produce a non-finite or singular projection.");
        if (!float.IsFinite(depth) || !float.IsFinite(offset) || offset == 0)
            throw new ArgumentOutOfRangeException(nameof(NearPlane),"Clipping planes produce a non-finite or singular projection.");
        return new FMatrix4x4(x,0,0,0, 0,y,0,0, 0,0,depth,offset, 0,0,-1,0);
    }

    /// <summary>Builds the inverse of the native Forge projection for the specified render target.</summary>
    /// <param name="width">Positive width of the depth-producing render target.</param>
    /// <param name="height">Positive height of that render target.</param>
    /// <returns>A matrix suitable for reconstructing camera-space positions from clip/NDC coordinates.</returns>
    public FMatrix4x4 GetInverseProjection(uint width, uint height) => GetProjectionMatrices(width,height).InverseProjection;

    /// <summary>Calculates a matching projection/inverse pair without requiring a window or GPU context.</summary>
    /// <param name="width">Positive width of the depth-producing render target.</param>
    /// <param name="height">Positive height of that render target.</param>
    /// <returns>Projection and its inverse in IgdrasilMath's mathematical row storage. No caller-side transpose is required by Rune SetMatrix.</returns>
    public (FMatrix4x4 Projection, FMatrix4x4 InverseProjection) GetProjectionMatrices(uint width, uint height)
    {
        var projection = GetProjection(width,height);
        var x = 1f / projection.M00;
        var y = 1f / projection.M11;
        var depth = 1f / projection.M23;
        var offset = projection.M22 / projection.M23;
        if (!float.IsFinite(x) || !float.IsFinite(y) || !float.IsFinite(depth) || !float.IsFinite(offset))
            throw new ArgumentOutOfRangeException(nameof(NearPlane),"Camera settings cannot produce a finite inverse projection.");
        return (projection,new FMatrix4x4(x,0,0,0, 0,y,0,0, 0,0,0,-1, 0,0,depth,offset));
    }
}
