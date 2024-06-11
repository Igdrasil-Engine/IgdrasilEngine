using System.Globalization;
using IgdrasilEngine.Engine.Graphics.StateProcessors;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Render;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.Containing;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Utils.Math;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Graphics.Drawables;

public class Sprite : GameObject, IDrawable, ITransformable, ISerialiable
{
    private static readonly VertexAttributes Attributes;
    private static readonly VertexBuffer<float> Vertices;

    static Sprite()
    {
        Attributes = new VertexAttributes();
        Vertices = new VertexBuffer<float>(BufferTarget.ArrayBuffer);
        Vertices.Load(new[]
        {
            0.5f,  0.5f, 0.0f, 0.0f,  // top right
            0.5f, -0.5f, 0.0f, 1.0f,  // bottom right
            -0.5f, -0.5f, 1.0f, 1.0f,  // bottom left
            -0.5f,  0.5f, 1.0f, 0.0f  // top left
        }, BufferUsage.StaticDraw);
        
        var triangles = new VertexBuffer<uint>(BufferTarget.ElementArrayBuffer);
        triangles.Load(new uint[]
        {
            0, 1, 3,   // first triangle
            1, 2, 3    // second triangle
        }, BufferUsage.StaticDraw);
    }
    

    public readonly Texture Texture;
    public Color4<Rgba> Color = Color4.White;

    public Sprite(Texture texture)
    {
        Texture = texture;
    }

    public Vector2 Scale { get; set; } = Vector2.One;
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }
    public Vector2 Center { get; set; }
    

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
        GL.BlendFunc(state.BaseBlend, state.DrawableBlend);
        
        GL.ActiveTexture(TextureUnit.Texture0);
        Texture.Bind();
        shader.Apply();
        shader.SetUniform("color", Color);
        state.Material.SetProperties(context);
        shader.SetUniform("zIndex", state.ZIndex);
        var transform = new Matrix3(
            state.Transform.Row0,
            state.Transform.Row1,
            state.Transform.Row2
        );
        ITransformable.Apply(this, ref transform);
        shader.SetUniform("transform", context.WorldToView(TransformMath.Expand(state.Transform)),  true);

        Attributes.Bind();
        GL.DrawElements(PrimitiveType.Triangles, 6, DrawElementsType.UnsignedInt, 0);
        
        Attributes.DisableAttribute(posAttr);
        Attributes.DisableAttribute(uvAttr);
    }

    public Box2 GetBounds()
    {
        return new Box2(-0.5f, -0.5f, 0.5f, 0.5f);
    }

    public Content Serialize(Container container)
    {
        var content = new Content(GetType(), GUID);
        content.Links.Add("Texture", container.AddContent(Texture));
        content.Links.Add("Color", container.AddContent(Color));
        
        content.Links.Add("Position", container.AddContent(Position));
        content.Data.Add("Rotation", Rotation.ToString(CultureInfo.InvariantCulture));
        content.Links.Add("Scale", container.AddContent(Scale));
        content.Links.Add("Center", container.AddContent(Center));
        return content;
    }

    public object Deserialize(Content data, Container container)
    {
        if (!data.Links.TryGetValue("Texture", out var guid) || !guid.HasValue)
            throw new IOException("Sprite parsing error! Texture value is incorrect!");
        if (container.GetObjectByGUID(guid.Value) is not Texture texture)
            throw new IOException("Sprite parsing error! Texture value is incorrect!");
        
        var sprite = new Sprite(texture)
        {
            GUID = data.GUID
        };
        
        if (!data.Links.TryGetValue("Position", out var positionGuid) || !positionGuid.HasValue)
            throw new IOException("Sprite parsing error! Position value is incorrect!");
        if (container.GetObjectByGUID(positionGuid.Value) is Vector2 position)
            sprite.Position = position;
        
        if (!data.Links.TryGetValue("Scale", out var scaleGuid) || !scaleGuid.HasValue)
            throw new IOException("Sprite parsing error! Scale value is incorrect!");
        if (container.GetObjectByGUID(scaleGuid.Value) is Vector2 scale)
            sprite.Scale = scale;
        
        if (!data.Data.TryGetValue("Rotation", out var rotationStr))
            throw new IOException("Transform parsing error! Rotation value is incorrect!");
        if (float.TryParse(rotationStr, out var rotation))
            sprite.Rotation = rotation;
        
        if (!data.Links.TryGetValue("Center", out var centerGuid) || !centerGuid.HasValue)
            throw new IOException("Sprite parsing error! Center value is incorrect!");
        if (container.GetObjectByGUID(centerGuid.Value) is Vector2 center)
            sprite.Center = center;
        
        if (!data.Links.TryGetValue("Color", out var colorGuid) || !colorGuid.HasValue)
            throw new IOException("Sprite parsing error! Center value is incorrect!");
        if (container.GetObjectByGUID(centerGuid.Value) is Color4<Rgba> color)
            sprite.Color = color;
        
        return sprite;
    }
}