using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.SceneManagement;
using Silk.NET.OpenGL;

#pragma warning disable CS8618

namespace IgdrasilEngine.Engine.Graphics.Drawables;

public class Sprite : IDrawable, ITransformable
{
    private Box2 _uv = new(0, 0, 1, 1);
    [SerializableField] public Vector2 Scale { get; set; } = Vector2.One;
    [SerializableField] public Vector2 Position { get; set; }
    [SerializableField] public float Rotation { get; set; }
    [SerializableField] public Vector2 Center { get; set; }


    [SerializableField] public string? TextureName;
    [SerializableField] public Box2 UV
    {
        get => _task.UV;
        set
        {
            _task?.Unload();
            _uv = value;
            if (_task == null) return;
            _task.UV = _uv;
            _task.Load();
        }
    }

    [SerializableField] public Vector4 Color = Vector4.One;
    
    [SerializableField] public BlendingFactor SourceBlend = BlendingFactor.SrcAlpha;
    [SerializableField] public BlendingFactor DestinationBlend = BlendingFactor.OneMinusSrcAlpha;

    private SpriteLoadingTask _task;
    public void Create()
    {
        _task = new SpriteLoadingTask();
        _task.UV = _uv;
        IgdrasilEngine.AddLoadingTask(_task);
    }

    public void Draw(Viewport viewport, RenderState state)
    {
        if (_task is not { Loaded: true }) return;
        if (IgdrasilEngine.Context == null)
            throw new RenderContextException("Render context not exists!");
        if (state.Material == null || !state.Material.IsShaderExists()) return;
        var textureBuffer = Engine.IgdrasilEngine.Context.GetTextureBuffer();
        if (TextureName == null || !textureBuffer.Contains(TextureName)) return;
        
        var posAttr = state.Material.GetAttributeLocation("Position");
        if (!posAttr.HasValue) return;
        var uvAttr = state.Material.GetAttributeLocation("UV");
        if (!uvAttr.HasValue) return;
        _task.Vertices.Bind();
        _task.Attributes.AddAttribute(posAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 0);
        _task.Attributes.AddAttribute(uvAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 2 * sizeof(float));
        
        _task.Attributes.EnableAttribute(posAttr.Value);
        _task.Attributes.EnableAttribute(uvAttr.Value);
        
        IgdrasilEngine.Context.SetActiveTexture(TextureUnit.Texture0);
        textureBuffer[TextureName].Bind();

        IgdrasilEngine.Context.SetBlend(SourceBlend, DestinationBlend);
        var transform = new Matrix3x3(state.Transform);
        ITransformable.Apply(this, ref transform);
        state.Material.SetSystemProperties(Color, state.ZIndex,  
            viewport.WorldToView(Matrix3x3.Expand(transform)).Transpose);
        state.Material.Apply();
        
        _task.Attributes.Bind();
        IgdrasilEngine.Context.DrawElements(PrimitiveType.Triangles, 0,6, DrawElementsType.UnsignedInt);
        
        _task.Attributes.DisableAttribute(posAttr.Value);
        _task.Attributes.DisableAttribute(uvAttr.Value);
    }

    public void Dispose()
    {
        _task.Unload();
        IgdrasilEngine.RemoveLoadingTask(_task);
    }

    public Box2 GetBounds()
    {
        return new Box2(-0.5f, -0.5f, 0.5f, 0.5f);
    }

    private class SpriteLoadingTask : GraphicsLoadingTask
    {
        public bool Loaded = false;
        public IVertexBuffer<float> Vertices;
        public IVertexBuffer<uint> Triangles;
        public IVertexAttributes Attributes;
        public Box2 UV;

        protected override void OnLoad()
        {
            if (IgdrasilEngine.Context == null) return;
            Attributes = IgdrasilEngine.Context.CreateVertexAttributes();
            Vertices = IgdrasilEngine.Context.CreateVertexBuffer<float>(BufferTargetARB.ArrayBuffer);
            Vertices.Load(new[]
            {
                0.5f,  0.5f, UV.Min.X, UV.Min.Y,  // top right
                0.5f, -0.5f, UV.Min.X, UV.Max.Y,  // bottom right
                -0.5f, -0.5f, UV.Max.X, UV.Max.Y,  // bottom left
                -0.5f,  0.5f, UV.Max.X, UV.Min.Y // top left
            }, BufferUsageARB.StaticDraw);
        
            Triangles = IgdrasilEngine.Context.CreateVertexBuffer<uint>(BufferTargetARB.ElementArrayBuffer);
            Triangles.Load(new uint[]
            {
                0, 1, 3,   // first triangle
                1, 2, 3    // second triangle
            }, BufferUsageARB.StaticDraw);
            Loaded = true;
        }

        protected override void OnUnload()
        {
            if (IgdrasilEngine.Context == null) return;
            Vertices.Dispose();
            Triangles.Dispose();
            Attributes.Dispose();
            Loaded = false;
        }
    }
}