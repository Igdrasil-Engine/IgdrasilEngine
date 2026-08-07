using IgdrasilEngine.Engine.Graphics.Buffers;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shaders;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Testing.Visual.Mocks;

public sealed class MockRenderContext : IRenderContext
{
    private readonly Buffer<IShader> _shaders = new();
    private readonly Buffer<ITexture> _textures = new();

    public List<RenderContextCall> Calls { get; } = [];

    public bool DepthTestEnabled { get; private set; } = true;

    public Buffer<IShader> GetShaderBuffer()
    {
        Record(nameof(GetShaderBuffer));
        return _shaders;
    }

    public Buffer<ITexture> GetTextureBuffer()
    {
        Record(nameof(GetTextureBuffer));
        return _textures;
    }

    public IVertexBuffer<T> CreateVertexBuffer<T>(BufferTargetARB target) where T : unmanaged
    {
        Record(nameof(CreateVertexBuffer), target, typeof(T));
        return new MockVertexBuffer<T>();
    }

    public IVertexAttributes CreateVertexAttributes()
    {
        Record(nameof(CreateVertexAttributes));
        return new MockVertexAttributes();
    }

    public ITexture CreateTexture(RawImage image)
    {
        Record(nameof(CreateTexture), image.Width, image.Height);
        return new MockTexture(image.Width, image.Height);
    }

    public void SetActiveTexture(TextureUnit unit)
    {
        Record(nameof(SetActiveTexture), unit);
    }

    public void SetPolygonMode(TriangleFace face, PolygonMode mode)
    {
        Record(nameof(SetPolygonMode), face, mode);
    }

    public void SetBlend(BlendingFactor source, BlendingFactor destination)
    {
        Record(nameof(SetBlend), source, destination);
    }

    public void SetDepthTest(bool enabled)
    {
        DepthTestEnabled = enabled;
        Record(nameof(SetDepthTest), enabled);
    }

    public IShader CreateShader(IReadOnlyList<ShaderScript> shaders)
    {
        Record(nameof(CreateShader), shaders.Count);
        return new MockShader();
    }

    public IShader CreateShader(CompiledShaderProgram shaderProgram)
    {
        Record(nameof(CreateShader), shaderProgram.Format, shaderProgram.Binary.Length);
        return new MockShader();
    }

    public void Clear(ClearBufferMask mask)
    {
        Record(nameof(Clear), mask);
    }

    public void ClearColor(FVector4 color)
    {
        Record(nameof(ClearColor), color);
    }

    public void DrawArrays(PrimitiveType primitiveType, int shift, uint size)
    {
        Record(nameof(DrawArrays), primitiveType, shift, size);
    }

    public void DrawElements(PrimitiveType primitiveType, int shift, uint size, DrawElementsType type)
    {
        Record(nameof(DrawElements), primitiveType, shift, size, type);
    }

    public IFramebuffer CreateFramebuffer(string textureName)
    {
        Record(nameof(CreateFramebuffer), textureName);
        return new MockFramebuffer(new MockTexture(1, 1));
    }

    public IFramebuffer CreateFramebuffer(uint id, Func<IVector2> viewportSize)
    {
        var size = viewportSize();
        Record(nameof(CreateFramebuffer), id, size);
        return new MockFramebuffer(id, null);
    }

    public int CountCalls(string name, DateTime? before = null, DateTime? after = null) => Calls.Count(call => 
            call.Name == name 
            && (!before.HasValue || call.Time >= before.Value) 
            && (!after.HasValue || call.Time <= after.Value)
    );

    private void Record(string name, params object?[] arguments)
    {
        Calls.Add(new RenderContextCall(name, arguments, DateTime.Now));
    }
}
