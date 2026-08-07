using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shaders;
using IgdrasilEngine.Engine.Mathematics.Boxes;

namespace IgdrasilEngine.Engine.Render.Components;

public class SingleMaterialRenderData : RenderData
{
    /// <summary>
    /// Сущность, к которой прикреплен этот компонент
    /// </summary>
    public override Entity? Entity { get; protected set; }
    /// <summary>
    /// Отрисовываемый объект
    /// </summary>
    [SerializableField, ShowInInspector] public IDrawable? Drawable;
    /// <summary>
    /// Материал рендеринга
    /// </summary>
    [SerializableField, ShowInInspector]  public Material Material { get; set; } = new("Unlit");
    /// <summary>
    /// Материалы рендеринга
    /// </summary>
    protected internal override Material?[] Materials => [Material];
    /// <summary>
    /// Получает отрисовываемый объект
    /// </summary>
    /// <returns>Отрисовываемый объект</returns>
    public override IDrawable? GetDrawable() => Drawable;
    /// <summary>
    /// Получает размер отрисовываемого объекта
    /// </summary>
    /// <returns>Размер отрисовываемого объекта</returns>
    public override FBox3 GetDrawableSize() => Drawable?.GetBounds() ?? default;
}