using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shaders;
using IgdrasilEngine.Engine.Mathematics.Boxes;

namespace IgdrasilEngine.Engine.Render.Components;
/// <summary>
/// Базовый класс для всех рендерных данных
/// </summary>
public abstract class RenderData : Component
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
}