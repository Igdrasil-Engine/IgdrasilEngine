using System.Security.Principal;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Buffers;
using IgdrasilEngine.Engine.Graphics.StateProcessors;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Render;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.Utils.Math;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Tilemap;

public class TilemapDrawable<T> : IDrawable where T : Tile
{
    public static readonly VertexAttributes Attributes;
    public static readonly VertexBuffer<float> Vertices;
    public static readonly VertexBuffer<uint> Triangles;

    static TilemapDrawable()
    {
       
        Attributes = new VertexAttributes();
        Vertices = new VertexBuffer<float>(BufferTarget.ArrayBuffer);
        Vertices.Load(new float[256 * 4], BufferUsage.DynamicDraw);
        
        Triangles = new VertexBuffer<uint>(BufferTarget.ElementArrayBuffer);
        Triangles.Load(new uint[256 * 6], BufferUsage.DynamicDraw);
    } 
    
    private readonly Tilemap<T> _tilemap;
    
    private readonly Dictionary<int, Queue<Vector2i>> _generator = new();
    private readonly uint[] _triangles = new uint[6];
    private readonly float[] _data = new float[16];

    public TilemapDrawable(Tilemap<T> tilemap)
    {
        _tilemap = tilemap;
    }

    public void Draw(RenderContext context, RenderState state)
    {
        if (state.Material?.Shader == null) return;
        var shader = state.Material.Shader;
        var posAttr = shader.GetAttributeLocation("Position");
        var uvAttr = shader.GetAttributeLocation("UV");
        Vertices.Bind();
        Attributes.AddAttribute(posAttr, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 0);
        Attributes.AddAttribute(uvAttr, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 2 * sizeof(float));

        Attributes.EnableAttribute(posAttr);
        Attributes.EnableAttribute(uvAttr);
        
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
            if (tile == null) continue;
            tile.Texture.Bind();

            var queue = _generator[id];
            var count = 0;
            uint index = 0;

            Vertices.ResetIndex();
            Triangles.ResetIndex();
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
                    tp = context.WorldToView(tp);
                    if (outside
                        && context.View.Min.X - 1 <= tp.X
                        && tp.X <= context.View.Max.X + 1
                        && context.View.Min.Y - 1 <= tp.Y
                        && tp.Y <= context.View.Max.Y + 1) outside = false;
                    var shift = i * 4;
                    _data[shift] = p.X;
                    _data[shift + 1] = p.Y;
                    _data[shift + 2] = b1;
                    _data[shift + 3] = b0;
                }

                if (outside) continue;
                Vertices.Update(_data);

                _triangles[0] = index;
                _triangles[1] = index + 1;
                _triangles[2] = index + 3;
                _triangles[3] = index + 1;
                _triangles[4] = index + 2;
                _triangles[5] = index + 3;
                Triangles.Update(_triangles);
                index += 4;
                count += 6;
            }

            GL.BlendFunc(state.BaseBlend, state.DrawableBlend);
            state.Material.Shader.Apply();
            shader.SetUniform("color", Color4.White);
            state.Material.SetProperties(context);
            shader.SetUniform("zIndex", state.ZIndex);
            shader.SetUniform("transform", context.WorldToView(TransformMath.Expand(state.Transform)),  true);


            Attributes.Bind();
            GL.DrawElements(PrimitiveType.Triangles, count, DrawElementsType.UnsignedInt, 0);
        }
        
        Attributes.DisableAttribute(posAttr);
        Attributes.DisableAttribute(uvAttr);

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