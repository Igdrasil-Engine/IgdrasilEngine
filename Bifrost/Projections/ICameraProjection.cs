using IgdrasilEngine.Engine.Mathematics.Boxes;
using IgdrasilEngine.Engine.Mathematics.Matrices;

namespace IgdrasilEngine.Engine.Bifrost.Projections;

/// <summary>
/// Интерфейс проекции камеры
/// </summary>
public interface ICameraProjection
{
    /// <summary>
    /// Вычисляет матрицу преобразования для заданной области
    /// </summary>
    /// <param name="box">Область для вычисления матрицы преобразования</param>
    /// <returns>Матрица преобразования</returns>
    public FMatrix4x4 ComputeTransform(FBox3 box);
}