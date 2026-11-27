using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Transformables;
using IgdrasilEngine.Engine.Utils.BVH;

namespace IgdrasilEngine.Engine.SceneManagement;
/// <summary>
/// Сцена, содержащая сущности и управляющая их жизненным циклом.
/// </summary>
public class Scene : Collection
{
    /// <summary>
    /// Буфер трансформов сцены
    /// </summary>
    internal readonly FBVH3D<FTransform3D> TransformBuffer = new();
    /// <summary>
    /// Коллекция трансформов сцены
    /// </summary>
    public IReadOnlyFBVH3D<FTransform3D> Transforms => TransformBuffer;

    /// <summary>Applies synchronous transform changes with one spatial-tree rebuild after the callback.</summary>
    /// <param name="update">Owner-thread transform changes; run spatial queries after this callback completes.</param>
    public void UpdateTransforms(Action update) => TransformBuffer.BatchUpdate(update);

    /// <summary>
    /// Конструктор сцены (приватный для предотвращения создания без параметров)
    /// </summary>
    private Scene() {}

    /// <summary>
    /// Конструктор сцены
    /// </summary>
    /// <param name="executeParentSystems">Выполнять ли системы родительской коллекции</param>
    public Scene(bool executeParentSystems = false) : base(executeParentSystems) { }
}
