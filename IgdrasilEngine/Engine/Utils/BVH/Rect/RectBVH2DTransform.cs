using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Box;

namespace IgdrasilEngine.Engine.Utils.BVH.Rect;

public abstract class RectBVH2DTransform<T> : Component where T : RectBVH2DTransform<T>
{
    protected internal abstract Box2 TreeAABB { get; set; }
    protected internal RectBVH2D<T>.Leaf? Location;

    public void FindNearest(float radius, ref List<T> result)
    {
        Location?.FindNearestBwd(TreeAABB.Center, radius, result);
    }

    public List<T> FindNearest(float radius)
    {
        var result = new List<T>();
        FindNearest(radius, ref result);
        return result;
    }
}