using IgdrasilEngine.Engine.Graphics.Structures.Shaders;
using IgdrasilEngine.Engine.Mathematics.Matrices;

namespace IgdrasilEngine.Engine.Graphics.Structures;

/// <summary>
/// Состояние рендера объекта
/// </summary>
/// <param name="transform">Преобразование объекта</param>
/// <param name="materials">Материалы объекта</param>
public struct RenderState(FMatrix4x4 transform, Material?[] materials)
{
    /// <summary>
    /// Преобразование объекта
    /// </summary>
    public FMatrix4x4 Transform = transform;
    /// <summary>
    /// Материалы объекта
    /// </summary>
    public readonly Material?[] Materials = materials;
    /// <summary>
    /// Создает состояние рендера на основе другого состояния и новых материалов
    /// </summary>
    /// <param name="state">Исходное состояние рендера</param>
    /// <param name="materials">Новые материалы</param>
    public RenderState(RenderState state, Material?[]  materials) : this(state.Transform, materials) {}
}