using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Render.Components;

/// <summary>
/// Камера для рендеринга сцены
/// </summary>
[Serializable]
public class Camera : Component
{   
    /// <summary>
    /// Сущность, к которой прикреплена эта камера
    /// </summary>
    public override Entity? Entity { get; protected  set; }
    /// <summary>
    /// Цвет фона камеры
    /// </summary>
    [SerializableField, ShowInInspector] public FVector4 BackgroundColor = Colors.Black;
    /// <summary>
    /// Поле зрения камеры
    /// </summary>
    [SerializableField, ShowInInspector] public Viewport? Viewport;
    /// <summary>
    /// Текстура рендеринга камеры
    /// </summary>
    [SerializableField, ShowInInspector] public RenderTexture? Texture;
}