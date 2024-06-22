using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.SceneManagement;

public abstract class BVH2DTransform<T> : Component where T : BVH2DTransform<T>
{
    protected internal abstract Vector2 TreePosition { get; set; }
    protected internal BVH2D<T>.Leaf? Location;

    public void FindNearest(float radius, ref List<T> result)
    {
        Location?.FindNearestBwd(TreePosition, radius, result);
    }

    public List<T> FindNearest(float radius)
    {
        var result = new List<T>();
        FindNearest(radius, ref result);
        return result;
    }
}