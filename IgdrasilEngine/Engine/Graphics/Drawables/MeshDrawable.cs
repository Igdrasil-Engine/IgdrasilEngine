using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Render.Structures;
using IgdrasilEngine.Engine.SceneManagement;

namespace IgdrasilEngine.Engine.Graphics.Drawables;

public class MeshDrawable : IDrawable, ITransformable
{
    public Vector2 Scale { get; set; } = Vector2.One;
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }
    public Vector2 Center { get; set; }
    private Mesh? _mesh;

    [SerializableField] public Mesh? Mesh
    {
        get => _mesh;
        set
        {
            _mesh = value;
            if (_mesh == null || _task == null) return;
            _task.Mesh = _mesh;
            _task.Unload();
            _task.Load();
        }
    }
    [SerializableField] public Vector4 Color = Vector4.One;

    private MeshLoadingTask _task;
    
    public void Create()
    { 
        _task = new MeshLoadingTask(_mesh);
        Igdrasil.AddLoadingTask(_task);
    }

    // TODO: Finish mesh drawable
    public void Draw(Viewport viewport, RenderState state)
    {
        throw new NotImplementedException();
    }

    public void Dispose()
    {
        _task.Unload();
        Igdrasil.RemoveLoadingTask(_task);
    }

    public Box2 GetBounds()
    {
        throw new NotImplementedException();
    }
    
    private class MeshLoadingTask : GraphicsLoadingTask
    {
        public Mesh? Mesh;

        public MeshLoadingTask(Mesh? mesh)
        {
            Mesh = mesh;
        }

        protected override void OnLoad()
        {
            throw new NotImplementedException();
        }

        protected override void OnUnload()
        {
            throw new NotImplementedException();
        }
    }
}