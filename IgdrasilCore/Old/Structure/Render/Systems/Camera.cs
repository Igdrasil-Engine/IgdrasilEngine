using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Objects.Components;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.SceneManagement;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Render.Systems;

public class Camera : ECS.System
{
    private static readonly List<Entity> Cameras = new();
    public static Entity CurrentCamera { get; private set; } 
    public static ECS.System CameraSystem { get; private set; }

    public static Entity GetCamera(int index) => Cameras[index];
    public static int GetCamerasCount() => Cameras.Count;

    public Camera(bool parallelUpdate = false) : base(false, false, parallelUpdate)
    {
    }

    public override void Start(Entity entity)
    {
        var state = entity.GetFirstComponent<CameraState>();
        if (state == null) return;
        var transform = entity.GetFirstComponent<Transform>();
        if (transform == null) return;
        Cameras.Add(entity);
            
        if (state.Context == IgdrasilEngine.GetRenderContext())
            CurrentCamera = entity;
        CameraSystem = this;
    }

    public override void Update(Entity entity, float deltaTime)
    {
        Render(entity);
    }

    public static void Render(int index)
    {
        Render(GetCamera(index));
    }

    public static void Render(Entity entity)
    {
        var state = entity.GetFirstComponent<CameraState>();
        if (state == null) return;

        if (state.Context == IgdrasilEngine.GetRenderContext())
            CurrentCamera = entity;
        
        var transform = entity.GetFirstComponent<Transform>();
        if (transform == null) return;
        
        if (SceneManager.Current == null) return;
        var context = state.Context;
        if (context == null) return;
        context.Transform = transform;
        context.Start();
        context.Clear();
        SceneManager.Current.Render(context);
    }

    public override void End(Entity entity)
    {
        Cameras.Clear();
    }
}