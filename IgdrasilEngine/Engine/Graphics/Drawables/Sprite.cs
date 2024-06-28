using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.SceneManagement;
using Silk.NET.OpenGL;
#pragma warning disable CS8618

namespace IgdrasilEngine.Engine.Graphics.Drawables;

public class Sprite : IDrawable, ITransformable
{
    private string? _textureName;
    private ITexture? _texture;
    
    public Vector2 Scale { get; set; }
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }
    public Vector2 Center { get; set; }


    [SerializableField]
    public string? TextureName
    {
        get => _textureName;
        set
        {
            _texture?.Dispose();
            _textureName = value;
            // TODO: Load texture
        }
    }
    [SerializableField] public Vector4 Color = Vector4.One;
    
    [SerializableField] public Material? Material;
    [SerializableField] public BlendingFactor BaseBlend = BlendingFactor.SrcAlpha;
    [SerializableField] public BlendingFactor DrawableBlend = BlendingFactor.OneMinusSrcAlpha;


    private IVertexBuffer<float> _vertices;
    private IVertexBuffer<uint> _triangles;
    private IVertexAttributes _attributes;
    public void Create(IRenderContext context)
    {
        _attributes = context.CreateVertexAttributes();
        _vertices = context.CreateVertexBuffer<float>(BufferTargetARB.ArrayBuffer);
        _vertices.Load(new[]
        {
            0.5f,  0.5f, 0.0f, 0.0f,  // top right
            0.5f, -0.5f, 0.0f, 1.0f,  // bottom right
            -0.5f, -0.5f, 1.0f, 1.0f,  // bottom left
            -0.5f,  0.5f, 1.0f, 0.0f  // top left
        }, BufferUsageARB.StaticDraw);
        
        _triangles = context.CreateVertexBuffer<uint>(BufferTargetARB.ElementArrayBuffer);
        _triangles.Load(new uint[]
        {
            0, 1, 3,   // first triangle
            1, 2, 3    // second triangle
        }, BufferUsageARB.StaticDraw);
    }

    public void Draw(IRenderContext context)
    {
        throw new NotImplementedException();
    }

    public void Draw(IRenderContext context, IViewport viewport, RenderState state)
    {
        if (Material == null || !Material.IsShaderExists(context)) return;
        
        var posAttr = Material.GetAttributeLocation(context, "Position");
        if (!posAttr.HasValue) return;
        var uvAttr = Material.GetAttributeLocation(context, "UV");
        if (!uvAttr.HasValue) return;
        _vertices.Bind();
        _attributes.AddAttribute(posAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 0);
        _attributes.AddAttribute(uvAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 2 * sizeof(float));
        
        _attributes.EnableAttribute(posAttr.Value);
        _attributes.EnableAttribute(uvAttr.Value);
        context.SetBlendFunction(BaseBlend, DrawableBlend);
        
        context.SetActiveTexture(TextureUnit.Texture0);
        _texture?.Bind();

        var transform = new Matrix3x3(state.Transform);
        ITransformable.Apply(this, ref transform);
        Material.SetSystemProperties(Color, state.ZIndex,  
            viewport.WorldToView(Matrix3x3.Expand(state.Transform)));
        Material.Apply(context);
        
        _attributes.Bind();
        context.DrawElements(PrimitiveType.Triangles, 0,6, DrawElementsType.UnsignedInt);
        
        _attributes.DisableAttribute(posAttr.Value);
        _attributes.DisableAttribute(uvAttr.Value);
    }

    public void Dispose(IRenderContext context)
    {
        _texture?.Dispose();
        _vertices.Dispose();
        _triangles.Dispose();
        _attributes.Dispose();
    }
}