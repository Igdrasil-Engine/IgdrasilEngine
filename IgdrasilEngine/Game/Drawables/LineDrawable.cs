using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.SceneManagement;
using Silk.NET.OpenGL;

#pragma warning disable CS8618

namespace IgdrasilEngine.Game.Drawables;

public class LineDrawable : IDrawable, ITransformable
{
    public Vector2 Scale { get; set; } = Vector2.One;
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }
    public Vector2 Center { get; set; }

    private Vector2[]? _line;

    [SerializableField]
    public Vector2[]? Line
    {
        get => _line;
        set
        {
            _line = value;
            if (_line == null || _task == null) return;
            _task.Quality = _line.Length;
            _task.Unload();
            _task.Load();
        }
    }

    [SerializableField] public float Thickness = 0.01f;
    private readonly uint[] _triangles = new uint[6];
    private readonly float[] _data = new float[4];

    [SerializableField] public Vector4 Color = Vector4.One;

    private CurveLoadingTask _task;
    public void Create()
    {
        _task = new CurveLoadingTask();
        if (_line != null)
            _task.Quality = _line.Length;
        Engine.IgdrasilEngine.AddLoadingTask(_task);
    }

    public void Draw(Viewport viewport, RenderState state)
    {
        if (Engine.IgdrasilEngine.Context == null)
            throw new RenderContextException("Render context not exists!");
        if (state.Material == null || !state.Material.IsShaderExists()) return;
        if (Line == null) return;
        
        var posAttr = state.Material.GetAttributeLocation("Position");
        if (!posAttr.HasValue) return;
        _task.Vertices.Bind();
        _task.Attributes.AddAttribute(posAttr.Value, 2, VertexAttribPointerType.Float, false, 2 * sizeof(float), 0);
        _task.Attributes.EnableAttribute(posAttr.Value);
        
        _task.Vertices.ResetIndex();
        _task.Triangles.ResetIndex();
        uint count = 0;
        uint index = 0;
        var prev = Line[0];
        var curr = Line[1];
        var normal = new Vector2(
            curr.Y - prev.Y,
            prev.X - curr.X
        ).Normalized * Thickness;
        _data[0] = prev.X + normal.X;
        _data[1] = prev.Y + normal.Y;
        _data[2] = prev.X - normal.X;
        _data[3] = prev.Y - normal.Y;
        _task.Vertices.Update(_data);
        for (var i = 1; i < Line.Length; i++)
        {
            index += 2;
            curr = Line[i];
            normal = new Vector2(
                curr.Y - prev.Y,
                prev.X - curr.X
            ).Normalized * Thickness;
            
            _data[0] = curr.X + normal.X;
            _data[1] = curr.Y + normal.Y;
            _data[2] = curr.X - normal.X;
            _data[3] = curr.Y - normal.Y;
            _task.Vertices.Update(_data);
            
            
            _triangles[0] = index - 2;
            _triangles[1] = index - 1;
            _triangles[2] = index + 1;
            _triangles[3] = index - 2;
            _triangles[4] = index + 1;
            _triangles[5] = index;
            _task.Triangles.Update(_triangles);
            count += 6;
            prev = curr;
        }
        
        var transform = new Matrix3x3(state.Transform);
        ITransformable.Apply(this, ref transform);
        state.Material.SetSystemProperties(Color, state.ZIndex,  
            viewport.WorldToView(Matrix3x3.Expand(state.Transform)));
        state.Material.Apply();
        
        _task.Attributes.Bind();
        Engine.IgdrasilEngine.Context.DrawElements(PrimitiveType.Triangles, 0, count, DrawElementsType.UnsignedInt);
        
        _task.Attributes.DisableAttribute(posAttr.Value);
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

    private class CurveLoadingTask : IGraphicsLoadingTask
    {
        public IVertexBuffer<float> Vertices;
        public IVertexBuffer<uint> Triangles;
        public IVertexAttributes Attributes;
        public int Quality;
        
        
        public void Load()
        {
            Attributes = Engine.IgdrasilEngine.Context.CreateVertexAttributes();
            Vertices = Engine.IgdrasilEngine.Context.CreateVertexBuffer<float>(BufferTargetARB.ArrayBuffer);
            Vertices.Load(new float[Quality * 4], BufferUsageARB.StaticDraw);
        
            Triangles = Engine.IgdrasilEngine.Context.CreateVertexBuffer<uint>(BufferTargetARB.ElementArrayBuffer);
            Triangles.Load(new uint[Quality * 6], BufferUsageARB.StaticDraw);
        }

        public void Unload()
        {
            Vertices.Dispose();
            Triangles.Dispose();
            Attributes.Dispose();
        }
    }
}