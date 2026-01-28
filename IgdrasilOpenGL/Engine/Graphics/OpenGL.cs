using IgdrasilEngine.Engine.Graphics.Core.OpenGL;

namespace IgdrasilEngine.Engine.Graphics;

/// <summary>
/// Инициализация OpenGL графического движка
/// </summary>
/// <remarks>
/// Этот класс предоставляет единую точку входа для регистрации OpenGL пайплайна в системе окон.
/// После инициализации OpenGL становится доступным в качестве движка рендера.
/// </remarks>
public static class OpenGL
{
    /// <summary>
    /// Инициализирует OpenGL графический движок и регистрирует его в системе окон
    /// </summary>
    /// <remarks>
    /// Должен быть вызван до создания игрового окна через <see cref="Igdrasil.InitializeWindow"/>.
    /// После вызова "OpenGL" становится доступным движком в <see cref="GameWindow.RenderEngines"/>.
    /// </remarks>
    /// <example>
    /// <code>
    /// OpenGL.Initialize();
    /// var options = new WindowOptions { Engine = "OpenGL" };
    /// Igdrasil.InitializeWindow(options);
    /// </code>
    /// </example>
    public static void Initialize() => 
        GameWindow.AddRenderEngine(
            "OpenGL", 
            tasks => new GLPipeline(tasks)
        );
}