using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Graphics;

public static class TransformMath
{
    public static void Translate(ref Matrix3 transform, Vector2 shift)
    {
        transform *= new Matrix3(
            1, 0, shift.X,
            0, 1, shift.Y,
            0, 0, 1);
    }
    public static void Scale(ref Matrix3 transform, Vector2 scale)
    {
        transform *= new Matrix3(
            scale.X, 0,       0,
            0,       scale.Y, 0,
            0,       0,       1);
    }
    public static void Scale(ref Matrix3 transform, Vector2 scale, Vector2 center)
    {
        transform *= new Matrix3(
            scale.X, 0,       center.X * (1 - scale.X),
            0,       scale.Y, center.Y * (1 - scale.Y),
            0,       0,       1);
    }
    public static void Rotate(ref Matrix3 transform, float angle)
    {
        var cos = MathF.Cos(angle);
        var sin = MathF.Sin(angle);
        transform *= new Matrix3(
            cos, -sin, 0,
            sin, cos,  0,
            0,   0,    1);
    }
    public static void Rotate(ref Matrix3 transform, float angle, Vector2 center)
    {
        var cos = MathF.Cos(angle);
        var sin = MathF.Sin(angle);
        transform *= new Matrix3(
            cos, -sin, center.X * (1 - cos) + center.Y * sin,
            sin, cos,  center.Y * (1 - cos) - center.X * sin,
            0,   0,    1);
    }
}