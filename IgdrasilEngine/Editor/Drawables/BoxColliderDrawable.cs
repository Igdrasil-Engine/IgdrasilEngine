using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics.Components;
using IgdrasilEngine.Engine.SceneManagement;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Editor.Drawables;

public class BoxColliderDrawable : IDrawable
{
    public AbstractBoxCollider Collider { get; set; }
    [SerializableField] public Vector4 Color = Vector4.One;
    
    [SerializableField] public BlendingFactor SourceBlend = BlendingFactor.SrcAlpha;
    [SerializableField] public BlendingFactor DestinationBlend = BlendingFactor.OneMinusSrcAlpha;

    private BoxColliderLoadingTask _task;
    public void Create()
    {
        _task = new BoxColliderLoadingTask();
        Engine.IgdrasilEngine.AddLoadingTask(_task);
    }

    public void Draw(Viewport viewport, RenderState state)
    {
        if (_task is not { Loaded: true }) return;
        if (Engine.IgdrasilEngine.Context == null)
            throw new RenderContextException("Render context not exists!");
        if (state.Material == null || !state.Material.IsShaderExists()) return;
        
        var posAttr = state.Material.GetAttributeLocation("Position");
        if (!posAttr.HasValue) return;
        var uvAttr = state.Material.GetAttributeLocation("UV");
        if (!uvAttr.HasValue) return;
        _task.Vertices.Bind();
        _task.Attributes.AddAttribute(posAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 0);
        _task.Attributes.AddAttribute(uvAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 2 * sizeof(float));
        
        _task.Attributes.EnableAttribute(posAttr.Value);
        _task.Attributes.EnableAttribute(uvAttr.Value);
        
        Engine.IgdrasilEngine.Context.SetBlend(SourceBlend, DestinationBlend);
        var transform = new Matrix3x3(state.Transform);
        ITransformable.Apply(Collider, ref transform);
        state.Material.SetSystemProperties(Color, state.ZIndex,  
            viewport.WorldToView(Matrix3x3.Expand(transform)).Transpose);
        state.Material.Apply();
        
        _task.Attributes.Bind();
        Engine.IgdrasilEngine.Context.DrawElements(PrimitiveType.Triangles, 0,6, DrawElementsType.UnsignedInt);
        
        _task.Attributes.DisableAttribute(posAttr.Value);
        _task.Attributes.DisableAttribute(uvAttr.Value);
    }

    public void Dispose()
    {
        _task.Unload();
        Engine.IgdrasilEngine.RemoveLoadingTask(_task);
    }

    public Box2 GetBounds()
    {
        return new Box2(-0.5f, -0.5f, 0.5f, 0.5f);
    }

    private class BoxColliderLoadingTask : GraphicsLoadingTask
    {
        public bool Loaded;
        public IVertexBuffer<float> Vertices;
        public IVertexBuffer<uint> Triangles;
        public IVertexAttributes Attributes;

        protected override void OnLoad()
        {
            Attributes = Engine.IgdrasilEngine.Context.CreateVertexAttributes();
            Vertices = Engine.IgdrasilEngine.Context.CreateVertexBuffer<float>(BufferTargetARB.ArrayBuffer);
            Vertices.Load(new[]
            {
                0.5f,  0.5f, 0.0f, 0.0f,  // top right
                0.5f, -0.5f, 0.0f, 1.0f,  // bottom right
                -0.5f, -0.5f, 1.0f, 1.0f,  // bottom left
                -0.5f,  0.5f, 1.0f, 0.0f  // top left
            }, BufferUsageARB.StaticDraw);
        
            Triangles = Engine.IgdrasilEngine.Context.CreateVertexBuffer<uint>(BufferTargetARB.ElementArrayBuffer);
            Triangles.Load(new uint[]
            {
                0, 1, 3,   // first triangle
                1, 2, 3    // second triangle
            }, BufferUsageARB.StaticDraw);
            Loaded = true;
        }

        protected override void OnUnload()
        {
            Vertices.Dispose();
            Triangles.Dispose();
            Attributes.Dispose();
            Loaded = false;
        }
    }
}