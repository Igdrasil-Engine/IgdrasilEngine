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
