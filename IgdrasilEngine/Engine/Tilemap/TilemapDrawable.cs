using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Buffers;
using IgdrasilEngine.Engine.Graphics.StateProcessors;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Tilemap;

public class TilemapDrawable<T> : IDrawable where T : Tile
{
    private readonly Tilemap<T> _tilemap;
    
    private readonly Dictionary<int, Queue<Vector2i>> _generator = new();
    private readonly uint[] _triangles = new uint[6];
    private readonly float[] _data = new float[36];

    public TilemapDrawable(Tilemap<T> tilemap)
    {
        _tilemap = tilemap;
    }

    public void Draw(RenderContext context, RenderState state)
    {
        if (context is not WindowRenderContext ctx) return;
        // Bounding box test
        
        var positions = _tilemap.GetTakenPositions();
        while (positions.MoveNext())
        {
            var id = _tilemap.GetTileID(positions.Current);
            if (!_generator.ContainsKey(id))
                _generator.Add(id, new Queue<Vector2i>());
            _generator[id].Enqueue(positions.Current);
        }

        GL.ActiveTexture(TextureUnit.Texture0);
        foreach (var id in _generator.Keys)
        {
            var tile = _tilemap.GetTile(id);
            if (tile == null || !TextureBuffer.Has(tile.Texture)) continue;
            var texture = TextureBuffer.Get(tile.Texture);
            GL.BindTexture(TextureTarget.Texture2D, texture.Handle);
            
            var queue = _generator[id];
            var count = 0;
            uint index = 0;
            
            ctx.Vertices.ResetIndex();
            ctx.Triangles.ResetIndex();
            while (queue.Count > 0)
            {
                var outside = true;
                var pos = queue.Dequeue();
                for (var i = 0; i < 4; i++)
                {
                    var b = (i & 2) == 2;
                    float b1 = b ? 0 : 1;
                    float b0 = (i & 1) == 1 ^ b ? 0 : 1;
                    var p = new Vector3(
                        (pos.X + b1 - 0.5f) * _tilemap.GridSize.X,
                        (pos.Y + b0 - 0.5f) * _tilemap.GridSize.Y,
                        1
                    );
                    p = state.Transform * p;
                    p.Z = state.ZIndex;
                    p = context.WorldToView(p);
                    if (outside 
                        && context.View.Min.X - 1 <= p.X 
                        && p.X <= context.View.Max.X + 1 
                        && context.View.Min.Y - 1 <= p.Y  
                        && p.Y <= context.View.Max.Y + 1) outside = false;
                    var shift = i * 9;
                    _data[shift] = p.X;
                    _data[shift + 1] = p.Y;
                    _data[shift + 2] = p.Z;

                    _data[shift + 3] = 1;
                    _data[shift + 4] = 1;
                    _data[shift + 5] = 1;
                    _data[shift + 6] = 1;

                    _data[shift + 7] = b1;
                    _data[shift + 8] = b0;
                }
                if (outside) continue;
                ctx.Vertices.Update(_data);
                
                _triangles[0] = index;
                _triangles[1] = index + 1;
                _triangles[2] = index + 3;
                _triangles[3] = index + 1;
                _triangles[4] = index + 2;
                _triangles[5] = index + 3;
                ctx.Triangles.Update(_triangles);
                index += 4;
                count += 6;
            }
            GL.BlendFunc(state.BaseBlend, state.DrawableBlend);
            if (state.Material?.Shader == null)
                GL.UseProgram(0);
            else
            {
                state.Material.Shader.Apply();
                state.Material.SetProperties(context);
            }
            ctx.Vertices.BindVAO();
            GL.DrawElements(BeginMode.Triangles, count, DrawElementsType.UnsignedInt, 0);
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

    public Box2 GetBounds()
    {
        return _tilemap.GetDrawableSize();
    }
}