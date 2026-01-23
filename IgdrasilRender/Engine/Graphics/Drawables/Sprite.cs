using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Boxes;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.OpenGL;

#pragma warning disable CS8618

namespace IgdrasilEngine.Engine.Graphics.Drawables;

public class Sprite : GameObject, IDrawable, ITransformable3D
{
    private FBox2 _uv = new(0, 0, 1, 1);
    public FVector3 Scale { get; set; } = FVector3.One;
    public FVector3 Position { get; set; }
    public FQuaternion Rotation { get; set; } = FQuaternion.Identity;
    public FVector3 Center { get; set; }


    [SerializableField, ShowInInspector] public string? TextureName;
    [SerializableField, ShowInInspector] public FBox2 UV
    {
        get => _uv;
        set
        {
            _task?.Unload();
            _uv = value;
            if (_task == null) return;
            _task.UV = _uv;
            _task.Load();
        }
    }
    
    [SerializableField, ShowInInspector] public BlendingFactor SourceBlend = BlendingFactor.SrcAlpha;
    [SerializableField, ShowInInspector] public BlendingFactor DestinationBlend = BlendingFactor.OneMinusSrcAlpha;

    private SpriteLoadingTask _task;
    public void Create()
    {
        _task = new SpriteLoadingTask
        {
            UV = _uv
        };
        Igdrasil.AddLoadingTask(_task);
    }

    public void Draw(Viewport viewport, RenderState state)
    {
        if (_task is not { Loaded: true }) return;
        if (Igdrasil.Context == null)
            throw new RenderContextException();
        var material = state.Materials[0];
        if (material == null || !material.IsShaderExists()) return;
        var textureBuffer = Igdrasil.Context.GetTextureBuffer();
        if (TextureName == null || !textureBuffer.Contains(TextureName)) return;
        
        var posAttr = material.GetAttributeLocation("Position");
        if (!posAttr.HasValue) return;
        var uvAttr = material.GetAttributeLocation("UV");
        if (!uvAttr.HasValue) return;
        _task.Vertices.Bind();
        _task.Attributes.AddAttribute(posAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 0);
        _task.Attributes.AddAttribute(uvAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 2 * sizeof(float));
        
        _task.Attributes.EnableAttribute(posAttr.Value);
        _task.Attributes.EnableAttribute(uvAttr.Value);
        
        Igdrasil.Context.SetActiveTexture(TextureUnit.Texture0);
        textureBuffer[TextureName].Bind();

        Igdrasil.Context.SetBlend(SourceBlend, DestinationBlend);
        var transform = new FMatrix4x4(state.Transform);
        ITransformable3D.Apply(this, ref transform);
        // material.SetSystemProperties(Color, viewport.WorldToView(transform).Transpose);
        if (!material.Apply()) return;
        if (!material.ApplyBaseProperties(viewport, transform)) return;
        
        _task.Attributes.Bind();
        Igdrasil.Context.DrawElements(PrimitiveType.Triangles, 0,6, DrawElementsType.UnsignedInt);
        
        _task.Attributes.DisableAttribute(posAttr.Value);
        _task.Attributes.DisableAttribute(uvAttr.Value);
    }

    public void Dispose()
    {
        if (_task == null) return;
        _task.Unload();
        Igdrasil.RemoveLoadingTask(_task);
    }

    public FBox3 GetBounds() => new(-0.5f, -0.5f, -0.5f, 0.5f, 0.5f, 0.5f);

    private class SpriteLoadingTask : GraphicsLoadingTask
    {
        public IVertexBuffer<float> Vertices;
        public IVertexBuffer<uint> Triangles;
        public IVertexAttributes Attributes;
        public FBox2 UV;

        protected override void OnLoad()
        {
            if (Igdrasil.Context == null) return;
            Attributes = Igdrasil.Context.CreateVertexAttributes();
            Vertices = Igdrasil.Context.CreateVertexBuffer<float>(BufferTargetARB.ArrayBuffer);
            Vertices.Load(new[]
            {
                0.5f,  0.5f, UV.Min.X, UV.Min.Y,  // top right
                0.5f, -0.5f, UV.Min.X, UV.Max.Y,  // bottom right
                -0.5f, -0.5f, UV.Max.X, UV.Max.Y,  // bottom left
                -0.5f,  0.5f, UV.Max.X, UV.Min.Y // top left
            }, BufferUsageARB.StaticDraw);
        
            Triangles = Igdrasil.Context.CreateVertexBuffer<uint>(BufferTargetARB.ElementArrayBuffer);
            Triangles.Load([
                0, 1, 3,   // first triangle
                1, 2, 3    // second triangle
            ], BufferUsageARB.StaticDraw);
        }

        protected override void OnUnload()
        {
            if (Igdrasil.Context == null) return;
            Vertices.Dispose();
            Triangles.Dispose();
            Attributes.Dispose();
        }

        public override string ToString() => "SpriteLoadingTask";
    }
}