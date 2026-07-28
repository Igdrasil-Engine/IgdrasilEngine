using IgdrasilEngine.Engine.Mathematics.Boxes;
using IgdrasilEngine.Engine.Mathematics.Matrices;

namespace IgdrasilEngine.Engine.Graphics.Projections;
/// <summary>
/// Проекция бесконечной перспективы
/// </summary>
public class InfinitePerspectiveProjection : ICameraProjection
{
    /// <summary>
    /// Вычисляет матрицу проекции камеры на основе заданной ограничивающей коробки
    /// </summary>
    /// <param name="box">Ограничивающая коробка</param>
    /// <returns>Матрица проекции камеры</returns>
    public FMatrix4x4 ComputeTransform(FBox3 box)
    {
        var n2 = -2f * box.Min.Z;
        
        var sum = box.Min + box.Max;
        var size = box.Size;
        
        sum.Z = -sum.Z;
        size.Z = -size.Z;
        return new FMatrix4x4(
            n2 / size.X, 0,           sum.X / size.X,  0,
            0,           n2 / size.Y, sum.Y / size.Y,  0,
            0,           0,           -1,              -n2,
            0,           0,           -1,              0
        );
    }
}