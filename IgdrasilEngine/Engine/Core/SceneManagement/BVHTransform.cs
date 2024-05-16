using IgdrasilEngine.Engine.Utils;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.SceneManagement;

public abstract class BVHTransform<T> where T : BVHTransform<T>
{
    protected internal abstract Vector2 TreePosition { get; set; }
    protected internal BVH<T>.Leaf? Location;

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