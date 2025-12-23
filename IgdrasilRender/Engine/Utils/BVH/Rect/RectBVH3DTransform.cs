using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Boxes;

namespace IgdrasilEngine.Engine.Utils.BVH.Rect;

public abstract class RectBVH3DTransform<T> : Component where T : RectBVH3DTransform<T>
{
    public abstract FBox3 AABB { get; protected set; }
    public RectBVH3D<T>.Leaf? Location { get; protected internal set; }

    public void FindNearest(float radius, List<T> result)
    {
        Location?.FindNearestBwd(AABB.Center, radius, result);
    }
    public void Collisions(List<T> result)
    {
        Location?.CollisionsBwd(AABB, result);
    }

    public List<T> FindNearest(float radius)
    {
        var result = new List<T>();
        FindNearest(radius, result);
        return result;
    }
}