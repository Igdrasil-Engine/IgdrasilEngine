using IgdrasilEngine.Engine.Graphics.Buffers;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shaders;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using Silk.NET.OpenGL;
using Silk.NET.Vulkan;
using PolygonMode = Silk.NET.OpenGL.PolygonMode;

namespace IgdrasilEngine.Engine.Graphics.Core.Vulkan;

public class VulkanRenderContext : IRenderContext
{
    /// <summary>
    /// Контекст Vulkan API из Silk.NET, используемый для работы с Vulkan в этом рендер-контексте.
    /// </summary>
    /// <remarks>
    /// Предоставляет доступ к основным функциям и структурам Vulkan API, необходимым для рендеринга.
    /// Экземпляр должен быть корректно инициализирован перед использованием в методах рендер-контекста.
    /// </remarks>
    private readonly Vk _vk;

    /// <summary>
    /// Создает контекст рендера OpenGL
    /// </summary>
    /// <param name="vk">Vulkan API контекст из Silk.NET</param>
    /// <remarks>
    /// Контекст должен быть создан только после инициализации OpenGL API.
    /// Обычно это происходит в <see cref="GLPipeline.OnLoad"/>.
    /// </remarks>
    public VulkanRenderContext(Vk vk)
    {
        _vk = vk;
    }
    
    /// <summary>
    /// Буфер созданных шейдеров с доступом по имени
    /// </summary>
    /// <remarks>Хранит все активные шейдеры, загруженные в этом контексте</remarks>
    private readonly Buffer<IShader> _shaderBuffer = new();
    
    /// <summary>
    /// Буфер созданных текстур с доступом по имени
    /// </summary>
    /// <remarks>Хранит все активные текстуры, загруженные в этом контексте</remarks>
    private readonly Buffer<ITexture> _textureBuffer = new();

    /// <summary>
    /// Получает буфер со всеми созданными шейдерами
    /// </summary>
    /// <returns>Буфер шейдеров с доступом по имени</returns>
    public Buffer<IShader> GetShaderBuffer() => _shaderBuffer;

    /// <summary>
    /// Получает буфер со всеми созданными текстурами
    /// </summary>
    /// <returns>Буфер текстур с доступом по имени</returns>
    public Buffer<ITexture> GetTextureBuffer() => _textureBuffer;

    public IVertexBuffer<T> CreateVertexBuffer<T>(BufferTargetARB target) where T : unmanaged
    {
        throw new NotImplementedException();
    }

    public IVertexAttributes CreateVertexAttributes()
    {
        throw new NotImplementedException();
    }

    public ITexture CreateTexture(RawImage image)
    {
        throw new NotImplementedException();
    }

    public void SetActiveTexture(TextureUnit unit)
    {
        throw new NotImplementedException();
    }

    public void SetPolygonMode(TriangleFace face, PolygonMode mode)
    {
        throw new NotImplementedException();
    }

    public void SetBlend(BlendingFactor source, BlendingFactor destination)
    {
        throw new NotImplementedException();
    }

    public void SetDepthTest(bool enabled)
    {
        throw new NotImplementedException();
    }

    public IShader CreateShader(IReadOnlyList<ShaderScript> shaders)
    {
        throw new NotImplementedException();
    }

    public IShader CreateShader(CompiledShaderProgram shaderProgram)
    {
        throw new NotImplementedException();
    }

    public void Clear(ClearBufferMask mask)
    {
        throw new NotImplementedException();
    }

    public void ClearColor(FVector4 color)
    {
        throw new NotImplementedException();
    }

    public void DrawArrays(PrimitiveType primitiveType, int shift, uint size)
    {
        throw new NotImplementedException();
    }

    public void DrawElements(PrimitiveType primitiveType, int shift, uint size, DrawElementsType type)
    {
        throw new NotImplementedException();
    }

    public IFramebuffer CreateFramebuffer(string textureName)
    {
        throw new NotImplementedException();
    }

    public IFramebuffer CreateFramebuffer(uint id, Func<IVector2> viewportSize)
    {
        throw new NotImplementedException();
    }
}