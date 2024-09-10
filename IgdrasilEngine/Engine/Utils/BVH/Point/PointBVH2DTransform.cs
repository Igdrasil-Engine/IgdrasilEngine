using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Utils.BVH.Point;

public abstract class PointBVH2DTransform<T> : Component where T : PointBVH2DTransform<T>
{
    protected internal abstract Vector2 TreePosition { get; set; }
    protected internal PointBVH2D<T>.Leaf? Location;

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