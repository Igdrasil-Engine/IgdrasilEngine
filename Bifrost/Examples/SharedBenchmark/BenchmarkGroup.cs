using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace Bifrost.Examples.Benchmarks;

internal sealed class BenchmarkGroup(string name, BenchmarkMesh mesh, FVector3[] positions, float scale)
{
    internal string Name { get; } = name;
    internal BenchmarkMesh Mesh { get; } = mesh;
    internal IReadOnlyList<FVector3> Positions { get; } = positions;
    internal int Count => Positions.Count;
    internal float Scale { get; } = scale;

    internal FMatrix4x4 Transform(int index, float seconds)
    {
        var model = FMatrix4x4.Identity;
        FMatrix4x4.Translate(ref model, Positions[index]);
        FMatrix4x4.Scale(ref model, Scale);
        FMatrix4x4.RotateY(ref model, seconds * 0.73f);
        FMatrix4x4.RotateX(ref model, seconds * 0.47f);
        return model;
    }
}
