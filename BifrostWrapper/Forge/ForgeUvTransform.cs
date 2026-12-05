using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Maps mesh UVs to an atlas rectangle as <c>uv * Scale + Offset</c>.</summary>
public readonly record struct ForgeUvTransform(float ScaleX, float ScaleY, float OffsetX, float OffsetY)
{
    /// <summary>The identity transform covering the complete texture.</summary>
    public static ForgeUvTransform Identity { get; } = new(1, 1, 0, 0);

    internal FVector4 ToNative() => new(ScaleX, ScaleY, OffsetX, OffsetY);
}
