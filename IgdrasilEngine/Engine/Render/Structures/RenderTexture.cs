using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Render.Structures;

public class RenderTexture : ITexture
{
    [SerializableField, ShowInInspector] private readonly Vector2I? _textureSizeIfNoteExists;
    [SerializableField, ShowInInspector] public string TextureName { get; private set; }
    
    public uint Width { get; private set; }
    public uint Height { get; private set; }
    
    public RenderTexture(string textureName, Vector2I? textureSizeIfNoteExists = null)
    {
        TextureName = textureName;
        _textureSizeIfNoteExists = textureSizeIfNoteExists;
        Igdrasil.AddLoadingTask(new RenderTextureLoadingTask(this));
    }

    private IFramebuffer _framebuffer;
    
    private void Initialize()
    {
        if (Igdrasil.Context == null)
            throw new NullReferenceException("Context not initialized!");
        var buffer = Igdrasil.Context.GetTextureBuffer();
        if (!buffer.Contains(TextureName))
        {
            if (!_textureSizeIfNoteExists.HasValue)
                throw new Exception($"Texture {TextureName} not found!");
            
            buffer[TextureName] = Igdrasil.Context.CreateTexture(new RawImage(
                (uint)_textureSizeIfNoteExists.Value.X,
                (uint)_textureSizeIfNoteExists.Value.Y)
            );
        }

        var texture = buffer[TextureName];
        Width = texture.Width;
        Height = texture.Height;
        _framebuffer = Igdrasil.Context.CreateFramebuffer(TextureName);
    }
    public void Bind() => _framebuffer.Bind();

    public void Unbind()
    {
        IFramebuffer.Screen?.Bind();
    }

    public void Dispose() => _framebuffer.Dispose();

    private class RenderTextureLoadingTask(RenderTexture texture) : GraphicsLoadingTask
    {
        protected override void OnLoad() => texture.Initialize();

        protected override void OnUnload() => texture.Dispose();
    }
}