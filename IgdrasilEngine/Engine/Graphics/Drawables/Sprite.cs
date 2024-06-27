using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.SceneManagement;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Drawables;

public class Sprite : IDrawable, ITransformable
{
    private string? _materialName;
    private IMaterial? _material;

    private string? _textureName;
    private ITexture? _texture;
    
    public Vector2 Scale { get; set; }
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }
    public Vector2 Center { get; set; }

    [SerializableField]
    public string? MaterialName
    {
        get => _materialName;
        set
        {
            _material?.Dispose();
            _materialName = value;
            // TODO: Load material
        }
    }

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

    [SerializableField] public float ZIndex;


    private IVertexBuffer<float> _vertices;
    private IVertexAttributes _attributes;
    public void Create(IRenderContext context)
    {
        _attributes = context.CreateVertexAttributes();
        _vertices = context.CreateVertexBuffer<float>(BufferTargetARB.ArrayBuffer);
        _vertices.Load(new[]
        {
            0.5f,  0.5f, Color.X, Color.Y, Color.Z, Color.W, 0.0f, 0.0f,  // top right
            0.5f, -0.5f, Color.X, Color.Y, Color.Z, Color.W, 0.0f, 1.0f,  // bottom right
            -0.5f, -0.5f, Color.X, Color.Y, Color.Z, Color.W, 1.0f, 1.0f,  // bottom left
            -0.5f,  0.5f, Color.X, Color.Y, Color.Z, Color.W, 1.0f, 0.0f  // top left
        }, BufferUsageARB.StaticDraw);
        
        var triangles = context.CreateVertexBuffer<uint>(BufferTargetARB.ElementArrayBuffer);
        triangles.Load(new uint[]
        {
            0, 1, 3,   // first triangle
            1, 2, 3    // second triangle
        }, BufferUsageARB.StaticDraw);
    }

    public void Draw(IRenderContext context)
    {
        
        _texture.Bind();
    }

    public void Dispose(IRenderContext context)
    {
        
    }
}