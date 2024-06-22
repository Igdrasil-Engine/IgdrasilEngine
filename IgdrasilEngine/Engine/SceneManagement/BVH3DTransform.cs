using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.SceneManagement;

public abstract class BVH3DTransform<T> where T : BVH3DTransform<T>
{
    protected internal abstract Vector3 TreePosition { get; set; }
    protected internal BVH3D<T>.Leaf? Location;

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