using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.BVH.Point;
using IgdrasilEngine.Engine.Utils.BVH.Rect;
using Silk.NET.OpenGL;
using static IgdrasilEngine.Engine.Igdrasil;

namespace IgdrasilEngine.Editor.Drawables;

public class PointBVHDrawable<T> : IDrawable where T : PointBVH2DTransform<T>
{
    public PointBVH2D<T> BVH { get; set; }
    [SerializableField] public Vector4 Color = Vector4.One;
    
    [SerializableField] public BlendingFactor SourceBlend = BlendingFactor.SrcAlpha;
    [SerializableField] public BlendingFactor DestinationBlend = BlendingFactor.OneMinusSrcAlpha;

    private RectBVHLoadingTask _task;
    public void Create()
    {
        _task = new RectBVHLoadingTask();
        AddLoadingTask(_task);
    }

    public void Draw(Viewport viewport, RenderState state)
    {  
        if (!_task.Loaded) return;
        if (Context == null)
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

        Context.SetBlend(SourceBlend, DestinationBlend);
        
        _task.Vertices.ResetIndex();
        _task.Triangles.ResetIndex();
        BVH.Render(_task.Vertices, _task.Triangles);
        // Console.WriteLine(BVH.Depth());
        state.Material.SetSystemProperties(Color, state.ZIndex,  
            viewport.WorldToView(Matrix3x3.Expand(state.Transform)).Transpose);
        state.Material.Apply();
        _task.Attributes.Bind();
        Context.DrawElements(PrimitiveType.Triangles, 0, _task.Triangles.Index, DrawElementsType.UnsignedInt);
        
        _task.Attributes.DisableAttribute(posAttr.Value);
        _task.Attributes.DisableAttribute(uvAttr.Value);
    }

    public Box2 GetBounds()
    {
        return BVH.GetBoundaryBox();
    }

    public void Dispose()
    {
        _task.Unload();
        RemoveLoadingTask(_task);
    }

    
    private class RectBVHLoadingTask : GraphicsLoadingTask
    {
        public IVertexBuffer<float> Vertices;
        public IVertexBuffer<uint> Triangles;
        public IVertexAttributes Attributes;

        protected override void OnLoad()
        {
            Attributes = Context.CreateVertexAttributes();
            Vertices = Context.CreateVertexBuffer<float>(BufferTargetARB.ArrayBuffer);
            Vertices.Load(new float[4096 * 16], BufferUsageARB.StaticDraw);

            Triangles = Context.CreateVertexBuffer<uint>(BufferTargetARB.ElementArrayBuffer);
            Triangles.Load(new uint[4096 * 6], BufferUsageARB.StaticDraw);
        }

        protected override void OnUnload()
        {
            Vertices.Dispose();
            Triangles.Dispose();
            Attributes.Dispose();
        }
    }
}