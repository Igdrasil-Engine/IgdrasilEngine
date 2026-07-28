using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Graphics.Core;

/// <summary>
/// Интерфейс фреймбуфера для графического контекста
/// </summary>
public interface IFramebuffer : IDisposable, IPointable<uint>
{
    /// <summary>
    /// Фреймбуфер экрана
    /// </summary>
    public static IFramebuffer? Screen
    {
        get
        {
            return Igdrasil.Context?.CreateFramebuffer(0, () => 
                new IVector2(Igdrasil.Window.Window.Size.X, Igdrasil.Window.Window.Size.Y));
        }
    }
    /// <summary>
    /// Текстура, связанная с фреймбуфером
    /// </summary>
    public ITexture? Texture { get; }
    /// <summary>
    /// Привязывает фреймбуфер к графическому контексту
    /// </summary>
    public void Bind();
}