using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Boxes;

namespace IgdrasilEngine.Engine.Render.Components;
/// <summary>
/// Базовый класс для всех рендерных данных
/// </summary>
public abstract class RenderData : Component, IComparable<RenderData>
{
    /// <summary>
    /// Слой рендеринга
    /// </summary>
    public RenderLayer Layer { get; set; } = RenderLayer.Default;
    /// <summary>
    /// Материалы рендеринга
    /// </summary>
    protected internal abstract Material?[] Materials { get; }
    /// <summary>
    /// Получает отрисовываемый объект
    /// </summary>
    /// <returns>Отрисовываемый объект</returns>
    public abstract IDrawable? GetDrawable();
    /// <summary>
    /// Получает размер отрисовываемого объекта
    /// </summary>
    /// <returns>Размер отрисовываемого объекта</returns>
    public abstract FBox3 GetDrawableSize();
    /// <summary>
    /// Сравнивает этот рендерный объект с другим для определения порядка отрисовки
    /// </summary>
    /// <param name="other">Другой рендерный объект для сравнения</param>
    /// <returns>Порядок отрисовки</returns>
    public int CompareTo(RenderData? other)
    {
        return other == null ? 0 : 111;
    } // TODO: Fix z ordering
}