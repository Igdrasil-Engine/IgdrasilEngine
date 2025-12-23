using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Math.Boxes;
using IgdrasilEngine.Engine.Math.Lines;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Utils.BVH.Rect;

public interface IReadOnlyRectBVH2D<T> where T : RectBVH2DTransform<T>
{
    public uint Depth();
    public List<T> FindNearest(FVector2 position, float radius);
    public void FindNearest(FVector2 position, float radius, List<T> result);
    public void Render(IVertexBuffer<float> vertices, IVertexBuffer<uint> triangles);
    public FBox2 GetBoundaryBox();
    public void Raycast(FRay2 ray, List<T> result);
    public void Linecast(FLine2 line, List<T> result);
    public void Collisions(FBox2 aabb, List<T> result);
    public List<T> Collisions(FBox2 aabb);
}