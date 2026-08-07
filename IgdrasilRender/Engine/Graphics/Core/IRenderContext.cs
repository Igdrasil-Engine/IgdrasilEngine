using IgdrasilEngine.Engine.Graphics.Buffers;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shaders;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core;
/// <summary>
/// Интерфейс графического контекста для управления рендерингом
/// </summary>
public interface IRenderContext
{
    /// <summary>
    /// Получает буфер шейдеров графического контекста
    /// </summary>
    /// <returns>Буфер шейдеров</returns>
    public Buffer<IShader> GetShaderBuffer();
    /// <summary>
    /// Получает буфер текстур графического контекста
    /// </summary>
    /// <returns>Буфер текстур</returns>
    public Buffer<ITexture> GetTextureBuffer();
    
    /// <summary>
    /// Создает вершинный буфер для указанного таргета
    /// </summary>
    /// <typeparam name="T">Тип данных вершин</typeparam>
    /// <param name="target">Цель буфера</param>
    /// <returns>Вершинный буфер</returns>
    public IVertexBuffer<T> CreateVertexBuffer<T>(BufferTargetARB target) where T : unmanaged;
    /// <summary>
    /// Создает атрибуты вершин
    /// </summary>
    /// <returns>Атрибуты вершин</returns>
    public IVertexAttributes CreateVertexAttributes();
    /// <summary>
    /// Создает текстуру из изображения
    /// </summary>
    /// <param name="image">Изображение для создания текстуры</param>
    /// <returns>Созданная текстура</returns>
    public ITexture CreateTexture(RawImage image);
    /// <summary>
    /// Устанавливает активную текстуру для рендеринга
    /// </summary>
    /// <param name="unit">Текстурный блок</param>
    public void SetActiveTexture(TextureUnit unit);
    /// <summary>
    /// Устанавливает режим полигонов для рендеринга
    /// </summary>
    /// <param name="face">Грань треугольника</param>
    /// <param name="mode">Режим полигонов</param>
    public void SetPolygonMode(TriangleFace face, PolygonMode mode);
    /// <summary>
    /// Устанавливает режим смешивания цветов
    /// </summary>
    /// <param name="source">Источник смешивания</param>
    /// <param name="destination">Назначение смешивания</param>
    public void SetBlend(BlendingFactor source, BlendingFactor destination);
    /// <summary>
    /// Включает или отключает проверку глубины.
    /// </summary>
    /// <param name="enabled">Включить проверку глубины</param>
    public void SetDepthTest(bool enabled);
    /// <summary>
    /// Создает шейдер из набора скриптов шейдеров
    /// </summary>
    /// <param name="shaders">Набор скриптов шейдеров</param>
    /// <returns>Созданный шейдер</returns>
    public IShader CreateShader(IReadOnlyList<ShaderScript> shaders);
    /// <summary>
    /// Создает шейдер из скомпилированной программы шейдера
    /// </summary>
    /// <param name="shaderProgram">Скомпилированная программа шейдера</param>
    /// <returns>Созданный шейдер</returns>
    public IShader CreateShader(CompiledShaderProgram shaderProgram);
    /// <summary>
    /// Очищает буферы рендеринга
    /// </summary>
    /// <param name="mask">Маска буферов для очистки</param>
    public void Clear(ClearBufferMask mask);
    /// <summary>
    /// Очищает цветовой буфер заданным цветом
    /// </summary>
    /// <param name="color">Цвет для очистки цветового буфера</param>
    public void ClearColor(FVector4 color);
    /// <summary>
    /// Выполняет отрисовку массивов примитивов
    /// </summary>
    /// <param name="primitiveType">Тип примитивов для отрисовки</param>
    /// <param name="shift">Смещение в массиве вершин</param>
    /// <param name="size">Количество вершин для отрисовки</param>
    public void DrawArrays(PrimitiveType primitiveType, int shift, uint size);
    /// <summary>
    /// Выполняет отрисовку элементов примитивов
    /// </summary>
    /// <param name="primitiveType">Тип примитивов для отрисовки</param>
    /// <param name="shift">Смещение в массиве вершин</param>
    /// <param name="size">Количество вершин для отрисовки</param>
    /// <param name="type">Тип элементов для отрисовки</param>
    public void DrawElements(PrimitiveType primitiveType, int shift, uint size, DrawElementsType type);
    /// <summary>
    /// Создает фреймбуфер для рендеринга в текстуру
    /// </summary>
    /// <param name="textureName">Имя текстуры для рендеринга</param>
    /// <returns>Созданный фреймбуфер</returns>
    public IFramebuffer CreateFramebuffer(string textureName);
    /// <summary>
    /// Создает фреймбуфер с заданным идентификатором и размером вьюпорта
    /// </summary>
    /// <param name="id">Идентификатор фреймбуфера</param>
    /// <param name="viewportSize">Размер вьюпорта</param>
    /// <returns>Созданный фреймбуфер</returns>
    public IFramebuffer CreateFramebuffer(uint id, Func<IVector2> viewportSize);
}
