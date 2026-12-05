using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Rendering.Components;

namespace IgdrasilEngine.Engine.Rendering;

/// <summary>A visible mesh candidate with a captured world matrix; resources can still be unbound.</summary>
/// <param name="Entity">Source entity.</param>
/// <param name="Renderer">Non-owning resource bindings.</param>
/// <param name="Transform">World matrix captured after ECS updates complete.</param>
public readonly record struct SceneRenderItem(Entity Entity, MeshRenderer Renderer, FMatrix4x4 Transform);
