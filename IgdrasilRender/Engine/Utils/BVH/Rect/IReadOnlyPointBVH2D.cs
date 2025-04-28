using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Lines;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Utils.BVH.Rect;

public interface IReadOnlyRectBVH2D<T> where T : RectBVH2DTransform<T>
{
    public uint Depth();
    public List<T> FindNearest(Vector2 position, float radius);
    public void FindNearest(Vector2 position, float radius, List<T> result);
    public void Render(IVertexBuffer<float> vertices, IVertexBuffer<uint> triangles);
    public Box2 GetBoundaryBox();
    public void Raycast(Ray2 ray, List<T> result);
    public void Linecast(Line2 line, List<T> result);
    public void Collisions(Box2 aabb, List<T> result);
    public List<T> Collisions(Box2 aabb);
}