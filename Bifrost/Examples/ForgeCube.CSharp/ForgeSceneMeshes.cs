using Bifrost.Examples.Benchmarks;
using IgdrasilEngine.Engine.Bifrost.Forge;

namespace Bifrost.Examples.ForgeCube;

internal sealed class ForgeSceneMeshes : IDisposable
{
    private readonly Dictionary<BenchmarkMesh, ForgeMesh> _meshes = [];

    internal ForgeSceneMeshes(ForgeContext context, BenchmarkScene scene)
    {
        try
        {
            foreach (var mesh in scene.Meshes)
                _meshes.Add(mesh, context.CreateMesh(mesh.Vertices, mesh.Indices));
        }
        catch { Dispose(); throw; }
    }

    internal ForgeMesh Get(BenchmarkMesh mesh) => _meshes[mesh];

    public void Dispose()
    {
        foreach (var mesh in _meshes.Values) mesh.Dispose();
        _meshes.Clear();
    }
}
