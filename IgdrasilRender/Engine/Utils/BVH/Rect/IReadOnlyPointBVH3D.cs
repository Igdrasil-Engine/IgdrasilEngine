using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Lines;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Utils.BVH.Rect;

public interface IReadOnlyRectBVH3D<T> where T : RectBVH3DTransform<T>
{
    public uint Depth();
    public List<T> FindNearest(Vector3 position, float radius);
    public void FindNearest(Vector3 position, float radius, List<T> result);
    public void Render(IVertexBuffer<float> vertices, IVertexBuffer<uint> triangles);
    public Box3 GetBoundaryBox();
    public void Raycast(Ray3 ray, List<T> result);
    public void Linecast(Line3 line, List<T> result);
    public void Collisions(Box3 aabb, List<T> result);
    public List<T> Collisions(Box3 aabb);
}