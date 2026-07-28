using IgdrasilEngine.Engine.Mathematics.Boxes;
using IgdrasilEngine.Engine.Mathematics.Matrices;

namespace IgdrasilEngine.Engine.Graphics.Projections;

/// <summary>
/// Ортографическая проекция
/// </summary>
public class OrthographicProjection : ICameraProjection
{
    /// <summary>
    /// Вычисляет матрицу проекции камеры на основе заданной ограничивающей коробки
    /// </summary>
    /// <param name="box">Ограничивающая коробка</param>
    /// <returns>Матрица проекции камеры</returns>
    public FMatrix4x4 ComputeTransform(FBox3 box)
    {
        var sum = box.Min + box.Max;
        var size = box.Size;
        return new FMatrix4x4(
            2f / size.X, 0,           0,           -sum.X / size.X,
            0,           2f / size.Y, 0,           sum.Y / size.Y,
            0,           0,           2f / size.Z, -sum.Z / size.Z,
            0,           0,           0,           1
        );
    }
}