using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Game.Tilemap;

public class TilemapDrawable<T> : IDrawable where T : Tile
{
    private readonly Tilemap<T> _tilemap;
    
    private readonly Dictionary<int, Queue<Vector2I>> _generator = new();
    private readonly uint[] _triangles = new uint[6];
    private readonly float[] _data = new float[16];

    public TilemapDrawable(Tilemap<T> tilemap)
    {
        _tilemap = tilemap;
    }

    private TilemapLoadingTask _task;
    public void Create()
    {
        _task = new TilemapLoadingTask();
        Engine.IgdrasilEngine.AddLoadingTask(_task);
    }

    public void Draw(Viewport viewport, RenderState state)
    {
        if (Engine.IgdrasilEngine.Context == null)
            throw new RenderContextException("Render context not exists!");
        if (state.Material == null || !state.Material.IsShaderExists()) return;
        var textureBuffer = Engine.IgdrasilEngine.Context.GetTextureBuffer();
        
        var posAttr = state.Material.GetAttributeLocation("Position");
        if (!posAttr.HasValue) return;
        var uvAttr = state.Material.GetAttributeLocation("UV");
        if (!uvAttr.HasValue) return;
        _task.Vertices.Bind();
        _task.Attributes.AddAttribute(posAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 0);
        _task.Attributes.AddAttribute(uvAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 2 * sizeof(float));

        _task.Attributes.EnableAttribute(posAttr.Value);
        _task.Attributes.EnableAttribute(uvAttr.Value);
        
        var positions = _tilemap.GetTakenPositions();
        while (positions.MoveNext())
        {
            var id = _tilemap.GetTileID(positions.Current);
            if (!_generator.ContainsKey(id))
                _generator.Add(id, new Queue<Vector2I>());
            _generator[id].Enqueue(positions.Current);
        }

        Engine.IgdrasilEngine.Context.SetActiveTexture(TextureUnit.Texture0);
        foreach (var id in _generator.Keys)
        {
            var tile = _tilemap.GetTile(id);
            if (tile?.TextureName == null || !textureBuffer.Contains(tile.TextureName)) continue;
            textureBuffer[tile.TextureName].Bind();

            var queue = _generator[id];
            uint count = 0;
            uint index = 0;

            _task.Vertices.ResetIndex();
            _task.Triangles.ResetIndex();
            while (queue.Count > 0)
            {
                var outside = true;
                var pos = queue.Dequeue();
                for (var i = 0; i < 4; i++)
                {
                    var b = (i & 2) == 2;
                    float b1 = b ? 0 : 1;
                    float b0 = (i & 1) == 1 ^ b ? 0 : 1;
                    var p = new Vector2(
                        (pos.X + b1 - 0.5f) * _tilemap.GridSize.X,
                        (pos.Y + b0 - 0.5f) * _tilemap.GridSize.Y
                    );
                    var tp = state.Transform * new Vector3(p.X, p.Y, 1);
                    tp.Z = state.ZIndex;
                    tp = viewport.WorldToView(tp);
                    if (outside
                        && viewport.View.Min.X - 1 <= tp.X
                        && tp.X <= viewport.View.Max.X + 1
                        && viewport.View.Min.Y - 1 <= tp.Y
                        && tp.Y <= viewport.View.Max.Y + 1) outside = false;
                    var shift = i * 4;
                    _data[shift] = p.X;
                    _data[shift + 1] = p.Y;
                    _data[shift + 2] = b1;
                    _data[shift + 3] = b0;
                }

                if (outside) continue;
                _task.Vertices.Update(_data);

                _triangles[0] = index;
                _triangles[1] = index + 1;
                _triangles[2] = index + 3;
                _triangles[3] = index + 1;
                _triangles[4] = index + 2;
                _triangles[5] = index + 3;
                _task.Triangles.Update(_triangles);
                index += 4;
                count += 6;
            }

            Engine.IgdrasilEngine.Context.SetBlend(_tilemap.SourceBlend, _tilemap.DestinationBlend);
            state.Material.SetSystemProperties(Vector4.One, state.ZIndex,  
                viewport.WorldToView(Matrix3x3.Expand(state.Transform)));
            state.Material.Apply();


            _task.Attributes.Bind();
            
            Engine.IgdrasilEngine.Context.DrawElements(PrimitiveType.Triangles, 0, count, DrawElementsType.UnsignedInt);
        }
        
        _task.Attributes.DisableAttribute(posAttr.Value);
        _task.Attributes.DisableAttribute(uvAttr.Value);

        // positions.Dispose();
        //
        // positions = _tilemap.GetTakenPositions();
        // while (positions.MoveNext())
        // {
        //     var position = positions.Current;
        //     var tile = _tilemap.GetTile(position);
        //     if (tile == null) continue;
        //
        //     var tileState = new RenderState(state);
        //     TransformMath.Translate(ref tileState.Transform, new Vector2(
        //         position.X * _tilemap.GridSize.X,
        //         position.Y * _tilemap.GridSize.Y
        //     ));
        //     context.Draw(SpriteBuffer.Get(tile.Texture), tileState);
        // }
    }

    public void Dispose()
    {
        _task.Unload();
        Engine.IgdrasilEngine.RemoveLoadingTask(_task);
    }

    public Box2 GetBounds()
    {
        return _tilemap.GetDrawableSize();
    }
    
    private class TilemapLoadingTask : IGraphicsLoadingTask
    {
        public IVertexBuffer<float> Vertices;
        public IVertexBuffer<uint> Triangles;
        public IVertexAttributes Attributes;
        public void Load()
        {
            Attributes = Engine.IgdrasilEngine.Context.CreateVertexAttributes();
            Vertices = Engine.IgdrasilEngine.Context.CreateVertexBuffer<float>(BufferTargetARB.ArrayBuffer);
            Vertices.Load(new float[256 * 16], BufferUsageARB.StaticDraw);
        
            Triangles = Engine.IgdrasilEngine.Context.CreateVertexBuffer<uint>(BufferTargetARB.ElementArrayBuffer);
            Triangles.Load(new uint[256 * 6], BufferUsageARB.StaticDraw);
        }

        public void Unload()
        {
            Vertices.Dispose();
            Triangles.Dispose();
            Attributes.Dispose();
        }
    }
}