using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Utils.BVH.Point;

public abstract class PointBVH3DTransform<T> where T : PointBVH3DTransform<T>
{
    protected internal abstract Vector3 TreePosition { get; set; }
    protected internal PointBVH3D<T>.Leaf? Location;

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