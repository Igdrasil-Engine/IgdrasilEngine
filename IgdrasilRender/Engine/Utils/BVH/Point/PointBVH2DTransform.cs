using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Utils.BVH.Point;

public abstract class PointBVH2DTransform<T> : Component where T : PointBVH2DTransform<T>
{
    public abstract FVector2 TreePosition { get; protected set; }
    public PointBVH2D<T>.Leaf? Location { get; protected internal set; }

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