using System.Runtime.InteropServices;
using Bifrost.Examples.Benchmarks;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Graphics.Core;
using Silk.NET.OpenGL;

namespace Bifrost.Examples.LegacyCube;

internal sealed class LegacySceneMesh : IDisposable
{
    private IVertexBuffer<float>? _vertices;
    private IVertexBuffer<uint>? _indices;
    private IVertexAttributes? _attributes;
    internal uint IndexCount { get; }

    internal LegacySceneMesh(IRenderContext context, BenchmarkMesh mesh)
    {
        IndexCount = checked((uint)mesh.Indices.Length);
        try
        {
            _attributes = context.CreateVertexAttributes(); _attributes.Bind();
            _vertices = context.CreateVertexBuffer<float>(BufferTargetARB.ArrayBuffer);
            _vertices.Load(MemoryMarshal.Cast<ForgeVertex, float>(mesh.Vertices.AsSpan()).ToArray(), BufferUsageARB.StaticDraw);
            _indices = context.CreateVertexBuffer<uint>(BufferTargetARB.ElementArrayBuffer);
            _indices.Load(mesh.Indices, BufferUsageARB.StaticDraw);
            _attributes.AddAttribute(0, 3, VertexAttribPointerType.Float, false, 32, 0);
            _attributes.AddAttribute(1, 2, VertexAttribPointerType.Float, false, 32, 12);
            _attributes.AddAttribute(2, 3, VertexAttribPointerType.Float, false, 32, 20);
            _attributes.EnableAttribute(0); _attributes.EnableAttribute(1); _attributes.EnableAttribute(2);
        }
        catch { Dispose(); throw; }
    }

    internal void Bind() => _attributes!.Bind();

    public void Dispose()
    {
        _vertices?.Dispose(); _indices?.Dispose(); _attributes?.Dispose();
        _vertices = null; _indices = null; _attributes = null;
    }
}
