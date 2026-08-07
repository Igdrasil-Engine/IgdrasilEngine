using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Render.Systems;
using IgdrasilEngine.Engine.Runtime.Task;
using IgdrasilEngine.Engine.Transformables;
using IgdrasilEngine.Engine.Utils.BVH;

namespace IgdrasilEngine.Engine.SceneManagement;
/// <summary>
/// Сцена, содержащая сущности и управляющая их рендерингом
/// </summary>
public class Scene : Collection
{
    /// <summary>
    /// Буфер камер сцены
    /// </summary>
    internal readonly List<Entity> CameraBuffer = [];
    /// <summary>
    /// Буфер трансформов сцены
    /// </summary>
    internal readonly FBVH3D<FTransform3D> TransformBuffer = new();
    /// <summary>
    /// Коллекция камер сцены
    /// </summary>
    public IReadOnlyCollection<Entity> Cameras => CameraBuffer;
    /// <summary>
    /// Основная камера сцены (первая попавшаяся без текстуры)
    /// </summary>
    public Entity? ScreenCamera => Cameras.LastOrDefault(entity => entity?.GetComponents<Camera>().Any(state => state.Texture == null) ?? false, null);

    /// <summary>
    /// Коллекция трансформов сцены
    /// </summary>
    public IReadOnlyFBVH3D<FTransform3D> Transforms => TransformBuffer;
    /// <summary>
    /// Очереди рендеринга сцены
    /// </summary>
    private readonly Queue<(Entity, Renderer, RenderData)> _defaultRenderQueue = new();
    /// <summary>
    /// Очереди прозрачного рендеринга сцены
    /// </summary>
    private readonly PriorityQueue<(Entity, Renderer, RenderData), float> _transparencyRenderQueue = new();

    /// <summary>
    /// Конструктор сцены (приватный для предотвращения создания без параметров)
    /// </summary>
    private Scene() {}

    /// <summary>
    /// Конструктор сцены
    /// </summary>
    /// <param name="executeParentSystems">Выполнять ли системы родительской коллекции</param>
    public Scene(bool executeParentSystems = false) : base(executeParentSystems) { }
    /// <summary>
    /// Выполняет рендеринг сцены
    /// </summary>
    /// <param name="viewport">Область просмотра для рендеринга</param>
    /// <param name="delta">Время, прошедшее с последнего кадра</param>
    public void Render(Viewport viewport, float delta)
    {
        LoadRenderQueue(transform => {
            var vec = viewport.WorldToView(transform.ToMatrix()) * FVector4.Ana;
            return -vec.Z / vec.W; // Z ordering
        }, _defaultRenderQueue, _transparencyRenderQueue);
        TaskManager.RenderUpdate();
        // First render opaque objects
        while (_defaultRenderQueue.Count > 0)
        {
            var (entity, system, data) = _defaultRenderQueue.Dequeue();
            system.OnRender(entity, data, viewport, delta);
        }
        // Then render transparent objects
        while (_transparencyRenderQueue.Count > 0)
        {
            var (entity, system, data) = _transparencyRenderQueue.Dequeue();
            system.OnRender(entity, data, viewport, delta);
        }
    }
}