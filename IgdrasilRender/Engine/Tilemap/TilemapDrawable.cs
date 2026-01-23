using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Boxes;
using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Tilemap;

public class TilemapDrawable<T> : IDrawable where T : Tile
{
    private readonly Tilemap<T> _tilemap;
    
    private readonly Dictionary<int, Queue<IVector3>> _generator = new();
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
        Igdrasil.AddLoadingTask(_task);
    }

    public void Draw(Viewport viewport, RenderState state)
    {
        if (_task is not { Loaded: true }) return;
        if (Igdrasil.Context == null)
            throw new RenderContextException();
        var textureBuffer = Igdrasil.Context.GetTextureBuffer();
        

        var positions = _tilemap.GetTakenPositions(viewport.View);
        foreach (var position in positions)
        {
            var id = _tilemap.GetTileID(position);
            if (!_generator.ContainsKey(id))
                _generator.Add(id, new Queue<IVector3>());
            _generator[id].Enqueue(position);
        }

        var materialId = -1;
        Material? material = null;
        uint? posAttr = null, uvAttr = null;
        Igdrasil.Context.SetActiveTexture(TextureUnit.Texture0);
        foreach (var id in _generator.Keys)
        {
            var tile = _tilemap.GetTile(id);
            if (tile?.TextureName == null || !textureBuffer.Contains(tile.TextureName)) continue;
            textureBuffer[tile.TextureName].Bind();

            var queue = _generator[id];
            uint count = 0;
            uint index = 0;

            // Prepare material
            if (materialId != tile.MaterialId())
            {
                materialId = tile.MaterialId();
                material = state.Materials[tile.MaterialId()];
                if (material == null || !material.IsShaderExists()) continue;
                posAttr = material.GetAttributeLocation("Position");
                if (!posAttr.HasValue) continue;
                uvAttr = material.GetAttributeLocation("UV");
                if (!uvAttr.HasValue) continue;
                _task.Vertices.Bind();
                _task.Attributes.AddAttribute(posAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float),
                    0);
                _task.Attributes.AddAttribute(uvAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float),
                    2 * sizeof(float));
            }

            if (!posAttr.HasValue || !uvAttr.HasValue || material == null)
                throw new WhatTheFuckException("HOW?? TilemapDrawable material attributes are null");
            _task.Attributes.EnableAttribute(posAttr.Value);
            _task.Attributes.EnableAttribute(uvAttr.Value);

            _task.Vertices.ResetIndex();
            _task.Triangles.ResetIndex();
            while (queue.Count > 0)
            {
                var outside = true;
                var pos = queue.Dequeue();
                for (var i = 0; i < 4; i++)
                {
                    var bx = (i & 2) == 2;
                    var by = (i & 1) == 1 ^ bx;
                    var p = new FVector3(
                        (pos.X + (bx ? 0 : 1) - 0.5f) * _tilemap.GridSize.X,
                        (pos.Y + (by ? 0 : 1) - 0.5f) * _tilemap.GridSize.Y,
                        pos.Z
                    );
                    // TODO: Rewrite frustum culling to GPU side
                    var tp = new FVector3(state.Transform * new FVector4(p));
                    tp = viewport.WorldToView(tp);
                    if (outside
                        && viewport.View.Min.X - 1 <= tp.X
                        && tp.X <= viewport.View.Max.X + 1
                        && viewport.View.Min.Y - 1 <= tp.Y
                        && tp.Y <= viewport.View.Max.Y + 1) outside = false;
                    var shift = i * 4;
                    _data[shift] = p.X;
                    _data[shift + 1] = p.Y;
                    _data[shift + 2] = bx ? tile.UV.Min.X : tile.UV.Max.X;
                    _data[shift + 3] = by ? tile.UV.Min.Y : tile.UV.Max.Y;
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

            Igdrasil.Context.SetBlend(_tilemap.SourceBlend, _tilemap.DestinationBlend);
            if (!material.Apply()) continue;
            if (!material.ApplyBaseProperties(viewport, state.Transform)) continue;


            _task.Attributes.Bind();
            
            Igdrasil.Context.DrawElements(PrimitiveType.Triangles, 0, count, DrawElementsType.UnsignedInt);
            
            _task.Attributes.DisableAttribute(posAttr.Value);
            _task.Attributes.DisableAttribute(uvAttr.Value);
        }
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
        Igdrasil.RemoveLoadingTask(_task);
    }

    public FBox3 GetBounds() => _tilemap.GetDrawableSize();

    private class TilemapLoadingTask : GraphicsLoadingTask
    {
        public IVertexBuffer<float> Vertices;
        public IVertexBuffer<uint> Triangles;
        public IVertexAttributes Attributes;
        protected override void OnLoad()
        {
            Attributes = Igdrasil.Context.CreateVertexAttributes();
            Vertices = Igdrasil.Context.CreateVertexBuffer<float>(BufferTargetARB.ArrayBuffer);
            Vertices.Load(new float[256 * 16], BufferUsageARB.StaticDraw);
        
            Triangles = Igdrasil.Context.CreateVertexBuffer<uint>(BufferTargetARB.ElementArrayBuffer);
            Triangles.Load(new uint[256 * 6], BufferUsageARB.StaticDraw);
        }

        protected override void OnUnload()
        {
            Vertices.Dispose();
            Triangles.Dispose();
            Attributes.Dispose();
        }
    }
}