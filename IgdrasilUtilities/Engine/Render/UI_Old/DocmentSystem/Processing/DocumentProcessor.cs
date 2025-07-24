using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Render.Structures;
using IgdrasilEngine.Engine.Render.UI_Old.Components;
using IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Processing.Drawables;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Processing;

 public class DocumentProcessor(DocumentDrawer drawer)
    {
        private const int QuadCount = 256;
        
        private IVertexBuffer<float> Vertices;
        private IVertexBuffer<uint> Triangles;
        private IVertexAttributes Attributes;
        private List<IDocumentDrawable> Drawables;
        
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
            
        }
        public void DrawRect(Box2 rect, Vector4 color)
        {
            if (!_isInitialized) return;
            
        }
        public void DrawImage(Box2 rect, string textureName, Vector4 color)
        {
            if (!_isInitialized) return;
            
        }
        public void DrawString(Vector2 position, string text, Font font, float size, Vector4 color)
        {
            if (!_isInitialized) return;
            
        }

        internal void Render()
        {
            if (!_isInitialized) return;
            var processor = new DocumentDrawableProcessor(
                Vertices,
                Triangles,
                Attributes,
                Viewport,
                ZIndex,
                Materials,
                SourceBlend,
                DestinationBlend
            );
            Drawables.ForEach(drawable => drawable.Draw(processor));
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