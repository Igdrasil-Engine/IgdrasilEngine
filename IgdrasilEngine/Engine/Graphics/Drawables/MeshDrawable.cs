using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Render.Structures;
using IgdrasilEngine.Engine.SceneManagement;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Drawables;

public class MeshDrawable : GameObject, IDrawable, ITransformable
{
    public Vector2 Scale { get; set; } = Vector2.One;
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }
    public Vector2 Center { get; set; }
    private Mesh? _mesh;

    [SerializableField, ShowInInspector] public Mesh? Mesh
    {
        get => _mesh;
        set
        {
            _mesh = value;
            if (_mesh == null || _task == null) return;
            _task.Mesh = _mesh;
            _mesh .MarkDirty();
        }
    }
    [SerializableField, ShowInInspector] public string? TextureName;

    [SerializableField, ShowInInspector] public Vector4 Color = Vector4.One;
    
    [SerializableField, ShowInInspector] public BlendingFactor SourceBlend = BlendingFactor.SrcAlpha;
    [SerializableField, ShowInInspector] public BlendingFactor DestinationBlend = BlendingFactor.OneMinusSrcAlpha;

    private MeshLoadingTask _task;
    
    public void Create()
    { 
        _task = new MeshLoadingTask(_mesh);
        Igdrasil.AddLoadingTask(_task);
    }

    public void Draw(Viewport viewport, RenderState state)
    {
        if (_task is not { Loaded: true } || Mesh == null) return;
        if (Mesh.IsDirty == true)
        {
            _task.Unload();
            _task.Load();
        }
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
        var transform = new Matrix3x3(state.Transform);
        ITransformable.Apply(this, ref transform);
        material.SetSystemProperties(Color, state.ZIndex,  
            viewport.WorldToView(Matrix3x3.Expand(transform)).Transpose);
        material.Apply();
        
        _task.Attributes.Bind();
        Igdrasil.Context.DrawElements(PrimitiveType.Triangles, 0, (uint) Mesh.Triangles.Length, DrawElementsType.UnsignedInt);
        
        _task.Attributes.DisableAttribute(posAttr.Value);
        _task.Attributes.DisableAttribute(uvAttr.Value);
    }

    public void Dispose()
    {
        _task.Unload();
        Igdrasil.RemoveLoadingTask(_task);
    }

    public Box2 GetBounds() => _task.Bounds;
    
    private class MeshLoadingTask : GraphicsLoadingTask
    {
        public IVertexBuffer<float> Vertices;
        public IVertexBuffer<uint> Triangles;
        public IVertexAttributes Attributes;
        public Box2 Bounds;
        public Mesh? Mesh;

        public MeshLoadingTask(Mesh? mesh)
        { 
            Mesh = mesh;
        }

        protected override void OnLoad()
        {
            if (Igdrasil.Context == null || Mesh == null) return;

            Bounds = new Box2(
                float.MaxValue, 
                float.MaxValue, 
                float.MinValue, 
                float.MinValue
            );
            var vertices = new float[Mesh.Vertices.Length * 4];
            for (var i = 0; i < Mesh.Vertices.Length; i++)
            {
                Bounds.Min = Vector2.ComponentMin(Bounds.Min, Mesh.Vertices[i].Position);
                Bounds.Max = Vector2.ComponentMax(Bounds.Max, Mesh.Vertices[i].Position);
                Mesh.Vertices[i].Load(vertices, i);
            }

            Attributes = Igdrasil.Context.CreateVertexAttributes();
            Vertices = Igdrasil.Context.CreateVertexBuffer<float>(BufferTargetARB.ArrayBuffer);
            Vertices.Load(vertices, BufferUsageARB.StaticDraw);
            Triangles = Igdrasil.Context.CreateVertexBuffer<uint>(BufferTargetARB.ElementArrayBuffer);
            Triangles.Load(Mesh.Triangles, BufferUsageARB.StaticDraw);
        }

        protected override void OnUnload()
        {
            if (Igdrasil.Context == null) return;
            Vertices.Dispose();
            Triangles.Dispose();
            Attributes.Dispose();
        }
    }
}