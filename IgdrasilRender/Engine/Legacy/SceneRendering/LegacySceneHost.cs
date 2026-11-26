using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Legacy;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Render.Pipeline;
using IgdrasilEngine.Engine.Render.Systems;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Transformables;

namespace IgdrasilEngine.Engine.Legacy.SceneRendering;

/// <summary>
/// Connects the retained OpenGL scene renderer to the isolated legacy window loop.
/// New Forge applications intentionally do not use this adapter.
/// </summary>
public static class LegacySceneHost
{
    private static GameWindow? _window;

    /// <summary>Initializes scene loading and attaches the legacy scene renderer to the legacy window.</summary>
    public static void Initialize(Dictionary<string, string>? scenePaths = null, TimeSpan? sceneLoadingTimeout = null)
    {
        if (_window is not null) throw new InvalidOperationException("Legacy scene host is already initialized.");
        var window = IgdrasilLegacy.Window ?? throw new InvalidOperationException("Initialize the legacy window first.");
        SceneManager.Initialize(scenePaths, sceneLoadingTimeout, loggerFactory: IgdrasilLegacy.GetLogger,
            requestScene: (path, callback) => IgdrasilLegacy.AssetManager.RequestAsset(path, callback),
            waitForAssetRequests: IgdrasilLegacy.AssetManager.WaitRequests);
        _window = window;
        window.OnRender += Render;
        IgdrasilLegacy.OnUpdate += Update;
        IgdrasilLegacy.OnClose += Shutdown;
    }

    /// <summary>Detaches the legacy window loop and clears scenes.</summary>
    public static void Shutdown()
    {
        if (_window is not null)
        {
            _window.OnRender -= Render;
            IgdrasilLegacy.OnUpdate -= Update;
            IgdrasilLegacy.OnClose -= Shutdown;
            _window = null;
        }
        SceneManager.Shutdown();
    }

    private static void Update(float delta) => SceneManager.Current?.Update(delta);

    private static void Render(IRenderContext context, float delta)
    {
        var scene = SceneManager.Current;
        if (scene is null) return;
        foreach (var entity in EnumerateEntities(scene))
        {
            var transform = entity.GetComponent<FTransform3D>();
            if (transform is null) continue;
            foreach (var camera in entity.GetComponents<Camera>())
            {
                context.ClearColor(camera.BackgroundColor);
                var viewport = camera.Viewport;
                if (viewport is null) continue;
                camera.Texture?.Bind();
                viewport.Transform = transform.ToMatrix();
                viewport.StartRender();
                RenderScene(scene, viewport, delta);
                RenderPipeline.Render(viewport, delta);
            }
        }
    }

    private static void RenderScene(Scene scene, Viewport viewport, float delta)
    {
        var opaque = new Queue<(Entity Entity, Renderer Renderer, RenderData Data)>();
        var transparent = new PriorityQueue<(Entity Entity, Renderer Renderer, RenderData Data), float>();
        foreach (var collection in EnumerateCollections(scene))
        foreach (var renderer in collection.Systems.OfType<Renderer>())
        foreach (var entity in EnumerateEntities(collection))
        {
            var transform = entity.GetComponent<FTransform3D>();
            if (transform is null) continue;
            foreach (var data in entity.GetComponents<RenderData>())
            {
                var item = (entity, renderer, data);
                if (data.Layer == RenderLayer.Transparent)
                {
                    var viewPosition = viewport.WorldToView(transform.ToMatrix()) * FVector4.Ana;
                    transparent.Enqueue(item, -viewPosition.Z / viewPosition.W);
                }
                else opaque.Enqueue(item);
            }
        }
        while (opaque.TryDequeue(out var item)) item.Renderer.OnRender(item.Entity, item.Data, viewport, delta);
        while (transparent.TryDequeue(out var item, out _)) item.Renderer.OnRender(item.Entity, item.Data, viewport, delta);
    }

    private static IEnumerable<Collection> EnumerateCollections(Collection collection)
    {
        yield return collection;
        foreach (var child in collection.Collections.Values)
        foreach (var nested in EnumerateCollections(child)) yield return nested;
    }

    private static IEnumerable<Entity> EnumerateEntities(Collection collection)
    {
        foreach (var entity in collection.Entities) yield return entity;
        foreach (var child in collection.Collections.Values)
        foreach (var entity in EnumerateEntities(child)) yield return entity;
    }
}
