using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.OpenGL;

#pragma warning disable CS8618

namespace IgdrasilEngine.Engine.Graphics.Drawables;

public class TextDrawable : GameObject, IDrawable, ITransformable3D
{
    public Vector3 Scale { get; set; } = Vector3.One;
    public Vector3 Position { get; set; }
    public Quaternion Rotation { get; set; } = Quaternion.Identity;
    public Vector3 Center { get; set; }

    private string _text = "";
    private Font? _font;

    [SerializableField, ShowInInspector]
    public Font? Font
    {
        get => _font;
        set
        {
            _task?.Unload();
            _font = value;
            if (_task == null) return;
            _task.Font = _font;
            _task?.Load();
        }
    }
    public void SetFont(Font font) => Font = font;

    [SerializableField, ShowInInspector]
    public string Text
    {
        get => _text;
        set
        {
            _task?.Unload();
            _text = value;
            if (_task == null) return;
            _task.Text = _text;
            _task.Load();
        }
    }
    public void SetText(string text) => Text = text;

    [SerializableField, ShowInInspector] public Vector4 Color = Vector4.One;
    
    [SerializableField, ShowInInspector] public BlendingFactor SourceBlend = BlendingFactor.SrcAlpha;
    [SerializableField, ShowInInspector] public BlendingFactor DestinationBlend = BlendingFactor.OneMinusSrcAlpha;

    private TextLoadingTask _task;
    public void Create()
    {
        _task = new TextLoadingTask
        {
            Text = Text,
            Font = Font
        };
        Igdrasil.AddLoadingTask(_task);
    }

    public void Draw(Viewport viewport, RenderState state)
    {
        if (_task is not { Loaded: true }) return;
        if (Igdrasil.Context == null)
            throw new RenderContextException();
        var material = state.Materials[0];
        if (material == null || !material.IsShaderExists()) return;
        var textureBuffer = Igdrasil.Context.GetTextureBuffer();
        if (Font?.Name == null || !textureBuffer.Contains(Font.Name)) return;
        
        var posAttr = material.GetAttributeLocation("Position");
        if (!posAttr.HasValue) return;
        var uvAttr = material.GetAttributeLocation("UV");
        if (!uvAttr.HasValue) return;
        _task.Vertices.Bind();
        _task.Attributes.AddAttribute(posAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 0);
        _task.Attributes.AddAttribute(uvAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 2 * sizeof(float));
        
        _task.Attributes.EnableAttribute(posAttr.Value);
        _task.Attributes.EnableAttribute(uvAttr.Value);
        
        Igdrasil.Context.SetActiveTexture(TextureUnit.Texture0);
        textureBuffer[Font.Name].Bind();

        Igdrasil.Context.SetBlend(SourceBlend, DestinationBlend);
        var transform = new Matrix4x4(state.Transform);
        ITransformable3D.Apply(this, ref transform);
        material.SetSystemProperties(Color, viewport.WorldToView(transform).Transpose);
        material.Apply();
        
        _task.Attributes.Bind();
        Igdrasil.Context.DrawElements(PrimitiveType.Triangles, 0,(uint)(6 * Text.Length), DrawElementsType.UnsignedInt);
        
        _task.Attributes.DisableAttribute(posAttr.Value);
        _task.Attributes.DisableAttribute(uvAttr.Value);
    }

    public void Dispose()
    {
        _task.Unload();
        Igdrasil.RemoveLoadingTask(_task);
    }

    public Box3 GetBounds() => new(-0.5f, -0.5f, -0.5f, 0.5f, 0.5f, 0.5f);

    private class TextLoadingTask : GraphicsLoadingTask
    {
        public bool Loaded;
        public IVertexBuffer<float> Vertices;
        public IVertexBuffer<uint> Triangles;
        public IVertexAttributes Attributes;
        public Font? Font;
        public string Text;

        protected override void OnLoad()
        {
            if (Igdrasil.Context == null || Font == null) return;
            Attributes = Igdrasil.Context.CreateVertexAttributes();
            Vertices = Igdrasil.Context.CreateVertexBuffer<float>(BufferTargetARB.ArrayBuffer);
            var vertices = new float[16 * Text.Length];
            var triangles = new uint[6 * Text.Length];

            var x = 0f;
            for (var i = 0; i < Text.Length; i++)
            {
                var pos = 16 * i;
                var uv = Font.GetCharacterUV(Text[i]);
                var size = Font.GetCharacterSize(Text[i]);
                vertices[pos + 8] = vertices[pos + 12] = x;
                vertices[pos] = vertices[pos + 4] = x + size.X;
                vertices[pos + 5] = vertices[pos + 9] = 0;
                vertices[pos + 1] = vertices[pos + 13] = size.Y;
                vertices[pos + 2] = vertices[pos + 6] = uv.Max.X;
                vertices[pos + 3] = vertices[pos + 15] = uv.Max.Y;
                vertices[pos + 10] = vertices[pos + 14] = uv.Min.X;
                vertices[pos + 7] = vertices[pos + 11] = uv.Min.Y;
                x += size.X;
                pos = 6 * i;
                var trig = (uint)(4 * i);
                triangles[pos] = trig;
                triangles[pos + 1] = triangles[pos + 3] = trig + 1;
                triangles[pos + 2] = triangles[pos + 5] = trig + 3;
                triangles[pos + 4] = trig + 2;
            }
            Vertices.Load(vertices, BufferUsageARB.StaticDraw);
            Triangles = Igdrasil.Context.CreateVertexBuffer<uint>(BufferTargetARB.ElementArrayBuffer);
            Triangles.Load(triangles, BufferUsageARB.StaticDraw);
            Loaded = true;
        }

        protected override void OnUnload()
        {
            if (Igdrasil.Context == null) return;
            Vertices.Dispose();
            Triangles.Dispose();
            Attributes.Dispose();
            Loaded = false;
        }
        public override string ToString() => $"TextLoading task for '{Text}' with font '{Font?.Name}'";
    }
}