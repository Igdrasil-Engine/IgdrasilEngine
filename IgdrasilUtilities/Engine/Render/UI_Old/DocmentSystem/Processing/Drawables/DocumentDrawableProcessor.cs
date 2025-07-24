using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Processing.Drawables;

public readonly struct DocumentDrawableProcessor(
    IVertexBuffer<float> vertices,
    IVertexBuffer<uint> triangles,
    IVertexAttributes attributes,
    Viewport viewport,
    float zIndex,
    Material?[] materials,
    BlendingFactor sourceBlend,
    BlendingFactor destinationBlend)
{
    public IVertexBuffer<float> Vertices { get; } = vertices;
    public IVertexBuffer<uint> Triangles { get; } = triangles;
    public IVertexAttributes Attributes { get; } = attributes;
    public Viewport Viewport { get; } = viewport;
    public float ZIndex { get; } = zIndex;
    public Material?[] Materials { get; } = materials;
    public BlendingFactor SourceBlend { get; } = sourceBlend;
    public BlendingFactor DestinationBlend { get; } = destinationBlend;
}