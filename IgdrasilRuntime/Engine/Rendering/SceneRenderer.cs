using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Rendering.Components;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Transformables;

namespace IgdrasilEngine.Engine.Rendering;

/// <summary>Translates active ECS entities into Forge draws after game updates have finished.</summary>
public sealed class SceneRenderer
{
    /// <summary>Captures cameras, visible render components and world transforms without accessing the GPU.</summary>
    /// <param name="scene">Scene to inspect; null produces a clear-only snapshot.</param>
    /// <returns>The selected view and visible mesh candidates.</returns>
    public SceneRenderSnapshot Capture(Scene? scene)
    {
        if (scene is null) return new(null, Array.Empty<SceneRenderItem>());
        var items = new List<SceneRenderItem>();
        var collections = new HashSet<Collection>(ReferenceEqualityComparer.Instance);
        var entities = new HashSet<Entity>(ReferenceEqualityComparer.Instance);
        SceneCamera? selected = null;
        FTransform3D? cameraTransform = null;
        Visit(scene);
        ForgeView? view = null;
        if (selected is not null && cameraTransform is not null)
        {
            if (!float.IsFinite(selected.VerticalFieldOfView) || selected.VerticalFieldOfView <= 0 || selected.VerticalFieldOfView >= MathF.PI ||
                !float.IsFinite(selected.NearPlane) || selected.NearPlane <= 0 || !float.IsFinite(selected.FarPlane) || selected.FarPlane <= selected.NearPlane)
                throw new InvalidOperationException("The selected scene camera has invalid perspective settings.");
            var world = cameraTransform.ToMatrix();
            if (!float.IsFinite(world.Determinant) || world.Determinant == 0)
                throw new InvalidOperationException("The selected camera needs an invertible world transform.");
            view = new ForgeView
            {
                View = world.Inverse, VerticalFieldOfView = selected.VerticalFieldOfView,
                NearPlane = selected.NearPlane, FarPlane = selected.FarPlane, ClearColor = selected.BackgroundColor
            };
        }
        return new(view, items.ToArray());

        void Visit(Collection collection)
        {
            if (!collections.Add(collection)) return;
            foreach (var entity in collection.Entities)
            {
                if (!entity.IsActive || !entities.Add(entity)) continue;
                var transform = entity.GetComponent<FTransform3D>();
                if (transform is null) continue;
                foreach (var camera in entity.GetComponents<SceneCamera>())
                    if (camera.IsActive && (selected is null || camera.Priority > selected.Priority))
                    { selected = camera; cameraTransform = transform; }
                foreach (var renderer in entity.GetComponents<MeshRenderer>())
                    if (renderer.IsVisible) items.Add(new(entity, renderer, transform.ToMatrix()));
            }
            foreach (var child in collection.Collections.Values) Visit(child);
        }
    }

    /// <summary>Queues bound meshes for the selected camera. The caller owns the frame and its presentation.</summary>
    /// <param name="scene">Scene to render.</param>
    /// <param name="frame">Active borrowed frame.</param>
    /// <returns>Number of queued draws.</returns>
    public int Draw(Scene? scene, ForgeFrame frame)
    {
        ArgumentNullException.ThrowIfNull(frame);
        var snapshot = Capture(scene);
        frame.SetView(snapshot.View ?? new ForgeView());
        if (snapshot.View is null) return 0;
        var draws = 0;
        foreach (var item in snapshot.Items)
        {
            var mesh = item.Renderer.Mesh ?? Igdrasil.Assets?.GetMesh(item.Renderer.MeshAsset);
            var material = item.Renderer.Material ?? Igdrasil.Assets?.GetMaterial(item.Renderer.MaterialAsset);
            if (mesh is null || material is null) continue;
            frame.Draw(mesh, material, item.Transform);
            draws++;
        }
        return draws;
    }
}
