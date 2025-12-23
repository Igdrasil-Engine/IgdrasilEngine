using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Math.Boxes;
using IgdrasilEngine.Engine.Math.Lines;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Utils.BVH.Rect;

public interface IReadOnlyRectBVH3D<T> where T : RectBVH3DTransform<T>
{
    public uint Depth();
    public List<T> FindNearest(FVector3 position, float radius);
    public void FindNearest(FVector3 position, float radius, List<T> result);
    public void Render(IVertexBuffer<float> vertices, IVertexBuffer<uint> triangles);
    public FBox3 GetBoundaryBox();
    public void Raycast(FRay3 ray, List<T> result);
    public void Linecast(FLine3 line, List<T> result);
    public void Collisions(FBox3 aabb, List<T> result);
    public List<T> Collisions(FBox3 aabb);
}