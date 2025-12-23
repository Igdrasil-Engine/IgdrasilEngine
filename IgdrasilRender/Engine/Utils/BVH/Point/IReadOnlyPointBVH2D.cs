using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Math.Boxes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Utils.BVH.Point;

public interface IReadOnlyPointBVH2D<T> where T : PointBVH2DTransform<T>
{
    public uint Depth();
    public List<T> FindNearest(FVector2 position, float radius);
    public void FindNearest(FVector2 position, float radius, List<T> result);
    public void Render(IVertexBuffer<float> vertices, IVertexBuffer<uint> triangles);
    public FBox2 GetBoundaryBox();
}