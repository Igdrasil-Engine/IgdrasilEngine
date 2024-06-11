using IgdrasilEngine.Engine.Graphics.Drawables;
using IgdrasilEngine.Engine.Graphics.StateProcessors;
using IgdrasilEngine.Engine.Graphics.Structures.Render;
using IgdrasilEngine.Engine.IO.Containing;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Utils.Math;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Graphics.Structures.Font;

public class MeshFont : GameObject, IFont, IDisposable
{
    private readonly byte[] _data;
    private readonly Dictionary<uint, (int, int)> _pointers;
    private readonly VertexAttributes Attributes;
    private readonly VertexBuffer<float> Vertices;
    private readonly VertexBuffer<uint> Triangles;
    private float MinY;
    private float MaxY;
    
    // Data format
    // 0 - 3 : vertices count * 2
    // 4 - 7 : triangles count * 3
    // cycle
    //      i - j : symbol, j = i + sizeof(char)
    //      j - k : vertexCount, k = j + sizeof(int)
    //      k -> m : vertices 
    //      m - n : triCount, n = m + sizeof(int)
    //      n -> p : triangles
    // cycle end
    
    public MeshFont(byte[] data)
    {
        _data = data;
        Attributes = new VertexAttributes();
        Vertices = new VertexBuffer<float>(BufferTarget.ArrayBuffer);
        Triangles = new VertexBuffer<uint>(BufferTarget.ArrayBuffer);
        _pointers = new Dictionary<uint, (int, int)>();

        var ptr = 0;
        var vertices = new float[BitConverter.ToInt32(data, ptr)];
        ptr += sizeof(int);
        var triangles = new uint[BitConverter.ToInt32(data, ptr)];
        ptr += sizeof(int);
        
        var vertex = 0;
        var triangle = 0;
        while (ptr < data.Length)
        {
            var symbol = BitConverter.ToUInt32(data, ptr);
            ptr += sizeof(uint);
            
            
            var vertexCount = BitConverter.ToInt32(data, ptr);
            ptr += sizeof(int);
            for (var i = 0; i < vertexCount; i++)
            {
                vertices[vertex + i] = BitConverter.ToSingle(data, ptr);
                ptr += sizeof(float);
            }
            vertex += vertexCount;
            
            
            var triangleCount = BitConverter.ToInt32(data, ptr);
            ptr += sizeof(int);
            _pointers.Add(symbol, (triangle, triangleCount));
            for (var i = 0; i < triangleCount; i++)
            {
                triangles[triangle + i] = BitConverter.ToUInt32(data, ptr);
                ptr += sizeof(uint);
            }
            triangle += triangleCount;
        }
        Vertices.Load(vertices, BufferUsage.StaticDraw);
        Triangles.Load(triangles, BufferUsage.StaticDraw);
    }

    public Box2 GetBounds(string text)
    {
        var length = text.Length * 0.5f;
        return new Box2( -length, MinY, length, MaxY);
    }

    public Content Serialize(Container container)
    {
        var content = new Content(GetType(), GUID);
        content.Data["RawFont"] = Convert.ToBase64String(_data);
        return content;
    }

    public object Deserialize(Content data, Container container)
    {
        return new MeshFont(Convert.FromBase64String(data.Data["RawFont"]));
    }

    public void Draw(Text text, RenderContext context, RenderState state)
    {
        if (state.Material?.Shader == null) return;
        var shader = state.Material.Shader;
        
        var posAttr = shader.GetAttributeLocation("Position");
        Vertices.Bind();
        Attributes.AddAttribute(posAttr, 2, 
            VertexAttribPointerType.Float, false, 2 * sizeof(float), 0);

        Attributes.EnableAttribute(posAttr);
        
        GL.BlendFunc(state.BaseBlend, state.DrawableBlend);
        shader.Apply();
        state.Material.SetProperties(context);
        shader.SetUniform("zIndex", state.ZIndex);
        
        var t = new Matrix3(
            state.Transform.Row0,
            state.Transform.Row1,
            state.Transform.Row2
        );
        ITransformable.Apply(text, ref t);
        for (var i = 0; i < text.Content.Length; i++)
        {
            var transform = TransformMath.Expand(t);
            transform *= new Matrix4(
                1, 0, 0, i - text.Content.Length * 0.5f,
                0, 1, 0, 0,
                0, 0, 1, 0,
                0, 0, 0, 1);
            transform *= new Matrix4(
                text.FontSize, 0, 0, 0,
                0, text.FontSize, 0, 0,
                0, 0, text.FontSize, 0,
                0, 0, 0, 1);

            text.ApplyTextEffects(ref transform, shader);
            shader.SetUniform("transform", context.WorldToView(transform), true);
            
            Attributes.Bind();
            var (pos, size) = _pointers[text.Content[i]];
            GL.DrawElements(PrimitiveType.Triangles, size, DrawElementsType.UnsignedInt, pos);
        }
        Attributes.DisableAttribute(shader.GetAttributeLocation("Position"));
    }

    public void Dispose()
    {
        Vertices.Dispose();
        Triangles.Dispose();
    }
}