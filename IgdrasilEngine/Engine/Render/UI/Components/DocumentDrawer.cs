using System.Numerics;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Render.Structures;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem;
using IgdrasilEngine.Engine.Render.UI.DocmentSystem.Style;
using IgdrasilEngine.Engine.SceneManagement;
using Silk.NET.OpenGL;
using Matrix4x4 = IgdrasilEngine.Engine.Math.Matrices.Matrix4x4;

namespace IgdrasilEngine.Engine.Render.UI.Components;

public class DocumentDrawer : RenderData
{
    public override Entity? Entity { get; internal set; }
    [SerializableField, ShowInInspector] public UIDocument? Document { get; set; }
    [SerializableField, ShowInInspector] public StyleSheet? StyleSheet { get; set; }
    
    private readonly DocumentDrawable _drawable;

    public DocumentDrawer() => _drawable = new DocumentDrawable(this);

    public override IDrawable GetDrawable() => _drawable;

    public override Box2 GetDrawableSize() => _drawable.GetBounds();

    private class DocumentDrawable(DocumentDrawer drawer) : IDrawable
    {
        private readonly RenderProcessor _processor = new(drawer);

        public void Create()
        {
            _processor.Create();
        }

        public void Draw(Viewport viewport, RenderState state)
        {
            _processor.Viewport = viewport;
            _processor.ZIndex = state.ZIndex;
            drawer.Document?.OnRenderIfEnabled(_processor);
        }

        public void Dispose() => _processor.Dispose();

        public Box2 GetBounds() => new(0, 0, 0, 0);
    }

    public class RenderProcessor(DocumentDrawer drawer)
    {
        private IVertexBuffer<float> Vertices;
        private IVertexBuffer<uint> Triangles;
        private IVertexAttributes Attributes;
        
        private DocumentDrawer _drawer = drawer;
        protected internal Viewport Viewport { get; set; }
        protected internal float ZIndex { get; set; }

        private RenderProcessorLoadingTask _task;
        internal void Create()
        {
            _task = new RenderProcessorLoadingTask(this);
            Igdrasil.AddLoadingTask(_task);
        }

        public void DrawRect(Box2 rect, Vector4 color)
        {
            
            
        }
        public void DrawImage(Box2 rect, string textureName, Vector4 color)
        {
            if (_task is not { Loaded: true }) return;
            if (Igdrasil.Context == null)
                throw new RenderContextException();
            if (SpriteMaterial == null || !SpriteMaterial.IsShaderExists()) return;
            var textureBuffer = Igdrasil.Context.GetTextureBuffer();
            if (!textureBuffer.Contains(textureName)) return;
        
            var posAttr = SpriteMaterial.GetAttributeLocation("Position");
            if (!posAttr.HasValue) return;
            var uvAttr = SpriteMaterial.GetAttributeLocation("UV");
            if (!uvAttr.HasValue) return;
            Vertices.Bind();
            Attributes.AddAttribute(posAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 0);
            Attributes.AddAttribute(uvAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 2 * sizeof(float));
        
            Attributes.EnableAttribute(posAttr.Value);
            Attributes.EnableAttribute(uvAttr.Value);
        
            Igdrasil.Context.SetActiveTexture(TextureUnit.Texture0);
            textureBuffer[textureName].Bind();

            Igdrasil.Context.SetBlend(SourceBlend, DestinationBlend);
            SpriteMaterial.SetSystemProperties(color, ZIndex, Matrix4x4.Identity.Transpose);
            SpriteMaterial.Apply();
        
            Attributes.Bind();
            Igdrasil.Context.DrawElements(PrimitiveType.Triangles, 0,6, DrawElementsType.UnsignedInt);
        
            Attributes.DisableAttribute(posAttr.Value);
            Attributes.DisableAttribute(uvAttr.Value);
        }
        public void DrawString(Box2 rect, string text, Font font, float size, Vector4 color)
        {
            
        }
        internal void Dispose()
        {
            _task.Unload();
            Igdrasil.RemoveLoadingTask(_task);
        }
        
        private class RenderProcessorLoadingTask(RenderProcessor processor) : GraphicsLoadingTask
        {
            protected override void OnLoad()
            {
                if (Igdrasil.Context == null) return;
                processor.Attributes = Igdrasil.Context.CreateVertexAttributes();
                processor.Vertices = Igdrasil.Context.CreateVertexBuffer<float>(BufferTargetARB.ArrayBuffer);
                processor.Vertices.Load(new float[16], BufferUsageARB.DynamicDraw);
                processor.Triangles = Igdrasil.Context.CreateVertexBuffer<uint>(BufferTargetARB.ElementArrayBuffer);
                processor.Triangles.Load(new uint[6], BufferUsageARB.DynamicDraw);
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
}
