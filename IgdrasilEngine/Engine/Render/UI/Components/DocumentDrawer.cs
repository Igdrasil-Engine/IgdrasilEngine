using System.Diagnostics.CodeAnalysis;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.References;
using IgdrasilEngine.Engine.IO.Serializables;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Render.Structures;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem.Style;
using Silk.NET.OpenGL;
using Matrix4x4 = IgdrasilEngine.Engine.Math.Matrices.Matrix4x4;

namespace IgdrasilEngine.Engine.Render.UI.Components;

public class DocumentDrawer : RenderData, IAssetSerializable
{
    public override Entity? Entity { get; internal set; }
    public UIDocument? Document { get; set; }
    public StyleSheet? StyleSheet { get; set; }
    
    private readonly DocumentDrawable _drawable;
    
    internal Dictionary<string, AbstractGameEvent> Events { get; } = new();
    [SerializableField, ShowInInspector] public Material? RectMaterial { get; set; }
    [SerializableField, ShowInInspector] public Material? SpriteMaterial { get; set; }
    [SerializableField, ShowInInspector] public Material? TextMaterial { get; set; }
    [SerializableField, ShowInInspector] public BlendingFactor SourceBlend
    {
        get => _drawable.SourceBlend;
        set => _drawable.SourceBlend = value;
    }

    [SerializableField, ShowInInspector]
    public BlendingFactor DestinationBlend
    {
        get => _drawable.DestinationBlend; 
        set => _drawable.DestinationBlend = value;
    }
    public DocumentDrawer() => _drawable = new DocumentDrawable(
        this, 
        BlendingFactor.SrcAlpha, 
        BlendingFactor.OneMinusSrcAlpha
    );

    protected internal override Material?[] Materials => [RectMaterial, SpriteMaterial, TextMaterial];
    public override IDrawable GetDrawable() => _drawable;
    public override Box2 GetDrawableSize() => _drawable.GetBounds();
    
    public bool TryGetEvent<T>(string name, [NotNullWhen(true)] out T? @event) where T : AbstractGameEvent
    {
        if (Events.TryGetValue(name, out var value) && value is T gameEvent)
        {
            @event = gameEvent;
            return true;
        }
        @event = null;
        return false;
    }
    
    private class DocumentDrawable(DocumentDrawer drawer, BlendingFactor sourceBlend, BlendingFactor destinationBlend) : IDrawable
    {
        private readonly DocumentProcessor _processor = new(drawer); 
        protected internal BlendingFactor SourceBlend { get; set; } = sourceBlend;
        protected internal BlendingFactor DestinationBlend { get; set; } = destinationBlend;

        public void Create()
        {
            _processor.Create();
            drawer.Document?.Load(_processor);
        }

        public void Draw(Viewport viewport, RenderState state)
        {
            _processor.Viewport = viewport;
            _processor.ZIndex = state.ZIndex;
            _processor.Materials = state.Materials;
            _processor.SourceBlend = SourceBlend;
            _processor.DestinationBlend = DestinationBlend;
            drawer.Document?.Render(_processor);
        }

        public void Dispose()
        {
            drawer.Document?.Close(_processor);
            _processor.Dispose();
        }

        public Box2 GetBounds() => new(0, 0, 0, 0);
    }

    public class DocumentProcessor(DocumentDrawer drawer)
    {
        private const int QuadCount = 256;
        
        private IVertexBuffer<float> Vertices;
        private IVertexBuffer<uint> Triangles;
        private IVertexAttributes Attributes;
        protected internal Viewport Viewport { get; set; }
        protected internal float ZIndex { get; set; }
        protected internal Material?[] Materials { get; set; }
        protected internal BlendingFactor SourceBlend { get; set; }
        protected internal BlendingFactor DestinationBlend { get; set; }

        private RenderProcessorLoadingTask _task;
        private bool _isInitialized;
        protected internal void Create()
        {
            _task = new RenderProcessorLoadingTask(this);
            Igdrasil.AddLoadingTask(_task);
            _isInitialized = true;
        }
        
        public bool AddEvent<T>(string name, T @event) where T : AbstractGameEvent => drawer.Events.TryAdd(name, @event);

        public void DrawMesh(Mesh mesh, Vector4 color)
        {
            if (!_isInitialized) return;
            
            if (_task is not { Loaded: true }) return;
            if (Igdrasil.Context == null)
                throw new RenderContextException();
            var material = Materials[0];
            if (material == null || !material.IsShaderExists()) return;
            var posAttr = material.GetAttributeLocation("Position");
            if (!posAttr.HasValue) return;
            var uvAttr = material.GetAttributeLocation("UV");
            if (!uvAttr.HasValue) return;
            Vertices.Bind();
            Attributes.AddAttribute(posAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 0);
            Attributes.AddAttribute(uvAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 2 * sizeof(float));
        
            Attributes.EnableAttribute(posAttr.Value);
            Attributes.EnableAttribute(uvAttr.Value);
        
            Igdrasil.Context.SetActiveTexture(TextureUnit.Texture0);

            Igdrasil.Context.SetBlend(SourceBlend, DestinationBlend);
            material.SetSystemProperties(color, ZIndex, Matrix3x3.Expand(Viewport.ScreenToViewMatrix()).Transpose);
            material.Apply();
        
            Attributes.Bind();
            Igdrasil.Context.DrawElements(PrimitiveType.Triangles, 0,6, DrawElementsType.UnsignedInt);
        
            Attributes.DisableAttribute(posAttr.Value);
            Attributes.DisableAttribute(uvAttr.Value);
        }
        public void DrawRect(Box2 rect, Vector4 color)
        {
            if (!_isInitialized) return;
            
            if (_task is not { Loaded: true }) return;
            if (Igdrasil.Context == null)
                throw new RenderContextException();
            var material = Materials[0];
            if (material == null || !material.IsShaderExists()) return;
            var posAttr = material.GetAttributeLocation("Position");
            if (!posAttr.HasValue) return;
            var uvAttr = material.GetAttributeLocation("UV");
            if (!uvAttr.HasValue) return;
            Vertices.Bind();
            Attributes.AddAttribute(posAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 0);
            Attributes.AddAttribute(uvAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 2 * sizeof(float));
        
            Attributes.EnableAttribute(posAttr.Value);
            Attributes.EnableAttribute(uvAttr.Value);
        
            Igdrasil.Context.SetActiveTexture(TextureUnit.Texture0);

            Igdrasil.Context.SetBlend(SourceBlend, DestinationBlend);
            material.SetSystemProperties(color, ZIndex, Matrix3x3.Expand(Viewport.ScreenToViewMatrix()).Transpose);
            material.Apply();
        
            Attributes.Bind();
            Igdrasil.Context.DrawElements(PrimitiveType.Triangles, 0,6, DrawElementsType.UnsignedInt);
        
            Attributes.DisableAttribute(posAttr.Value);
            Attributes.DisableAttribute(uvAttr.Value);
        }
        public void DrawImage(Box2 rect, string textureName, Vector4 color)
        {
            if (!_isInitialized) return;
            
            if (_task is not { Loaded: true }) return;
            if (Igdrasil.Context == null)
                throw new RenderContextException();
            var material = Materials[1];
            if (material == null || !material.IsShaderExists()) return;
            var textureBuffer = Igdrasil.Context.GetTextureBuffer();
            if (!textureBuffer.Contains(textureName)) return;
        
            var posAttr = material.GetAttributeLocation("Position");
            if (!posAttr.HasValue) return;
            var uvAttr = material.GetAttributeLocation("UV");
            if (!uvAttr.HasValue) return;
            Vertices.Bind();
            Attributes.AddAttribute(posAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 0);
            Attributes.AddAttribute(uvAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 2 * sizeof(float));
        
            Attributes.EnableAttribute(posAttr.Value);
            Attributes.EnableAttribute(uvAttr.Value);
        
            Igdrasil.Context.SetActiveTexture(TextureUnit.Texture0);
            textureBuffer[textureName].Bind();

            Igdrasil.Context.SetBlend(SourceBlend, DestinationBlend);
            material.SetSystemProperties(color, ZIndex, Matrix4x4.Identity.Transpose);
            material.Apply();
        
            Attributes.Bind();
            Igdrasil.Context.DrawElements(PrimitiveType.Triangles, 0,6, DrawElementsType.UnsignedInt);
        
            Attributes.DisableAttribute(posAttr.Value);
            Attributes.DisableAttribute(uvAttr.Value);
        }
        public Box2? DrawString(Vector2 position, string text, Font font, float size, Vector4 color)
        {
            if (!_isInitialized) return null;
            
            if (_task is not { Loaded: true }) return null;
            if (Igdrasil.Context == null)
                throw new RenderContextException();
            var material = Materials[2];
            if (material == null || !material.IsShaderExists()) return null;
            var textureBuffer = Igdrasil.Context.GetTextureBuffer();
            if (!textureBuffer.Contains(font.Name)) return null;
        
            var posAttr = material.GetAttributeLocation("Position");
            if (!posAttr.HasValue) return null;
            var uvAttr = material.GetAttributeLocation("UV");
            if (!uvAttr.HasValue) return null;
            Vertices.Bind();
            Attributes.AddAttribute(posAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 0);
            Attributes.AddAttribute(uvAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 2 * sizeof(float));
        
            Attributes.EnableAttribute(posAttr.Value);
            Attributes.EnableAttribute(uvAttr.Value);
        
            Igdrasil.Context.SetActiveTexture(TextureUnit.Texture0);
            textureBuffer[font.Name].Bind();

            Igdrasil.Context.SetBlend(SourceBlend, DestinationBlend);
            material.SetSystemProperties(color, ZIndex, Matrix4x4.Identity.Transpose);
            material.Apply();
        
            Attributes.Bind();
            Igdrasil.Context.DrawElements(PrimitiveType.Triangles, 0,(uint)(6 * text.Length), DrawElementsType.UnsignedInt);
        
            Attributes.DisableAttribute(posAttr.Value);
            Attributes.DisableAttribute(uvAttr.Value);

            return new Box2();
        }

        public Vector2? GetStringSize(string text, Font font, float size)
        {
            if (!_isInitialized) return null;
            var x = 0f;
            var y = 0f;
            foreach (var charSize in text.Select(font.GetCharacterSize))
            {
                x += charSize.X;
                y = MathF.Max(y, charSize.Y);
            }
            return new Vector2(x, y);
        }
        
        protected internal void Dispose()
        {
            _isInitialized = false;
            _task.Unload();
            Igdrasil.RemoveLoadingTask(_task);
        }
        
        private class RenderProcessorLoadingTask(DocumentProcessor processor) : GraphicsLoadingTask
        {
            protected override void OnLoad()
            {
                if (Igdrasil.Context == null) return;
                processor.Attributes = Igdrasil.Context.CreateVertexAttributes();
                processor.Vertices = Igdrasil.Context.CreateVertexBuffer<float>(BufferTargetARB.ArrayBuffer);
                processor.Vertices.Load(new float[16 * QuadCount], BufferUsageARB.DynamicDraw);
                processor.Triangles = Igdrasil.Context.CreateVertexBuffer<uint>(BufferTargetARB.ElementArrayBuffer);
                processor.Triangles.Load(new uint[6 * QuadCount], BufferUsageARB.DynamicDraw);
            }

            protected override void OnUnload()
            {
                if (Igdrasil.Context == null) return;
                processor.Vertices.Dispose();
                processor.Triangles.Dispose();
                processor.Attributes.Dispose();
            }
        }
    }

    public void Serialize(BundleDataBlock block, AssetBundle bundle, IDictionary<object, BundleDataBlock> blocks)
    {
        if (Document != null) block.References["Document"] = new StringReference(UIDocument.Serialize(Document));
        
        if (StyleSheet != null) block.References["Style"] = new StringReference(StyleSheet.Serialize(StyleSheet));
    }

    public void Deserialize(BundleDataBlock block, AssetBundle bundle, IDictionary<Guid, object> objects)
    {
        if (block.References.TryGetValue("Document", out var documentReference) 
            && documentReference is StringReference stringDocumentReference) 
            Document = UIDocument.Deserialize(stringDocumentReference.Value);
        
        if (block.References.TryGetValue("Style", out var styleReference) 
            && styleReference is StringReference stringStyleReference) 
            StyleSheet = StyleSheet.Deserialize(stringStyleReference.Value);
    }
}
