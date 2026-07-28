using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Mathematics.Boxes;

namespace IgdrasilEngine.Engine.Graphics;

/// <summary>
/// Интерфейс для объектов, которые могут быть отрисованы
/// </summary>
public interface IDrawable
{
    /// <summary>
    /// Инициализирует объект для отрисовки
    /// </summary>
    public void Create();

    /// <summary>
    /// Отрисовывает объект в заданном вьюпорте с указанным состоянием рендера
    /// </summary>
    /// <param name="viewport">Вьюпорт для отрисовки</param>
    /// <param name="state">Состояние рендера</param>
    public void Draw(Viewport viewport, RenderState state);

    /// <summary>
    /// Возвращает габаритный бокс объекта
    /// </summary>
    /// <returns>Габаритный бокс объекта</returns>
    public FBox3 GetBounds();

    /// <summary>
    /// Освобождает ресурсы, занятые объектом
    /// </summary>
    public void Dispose();
}