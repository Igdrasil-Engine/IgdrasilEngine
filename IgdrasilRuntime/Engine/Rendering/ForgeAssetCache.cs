using IgdrasilEngine.Engine.Bifrost.Forge;

namespace IgdrasilEngine.Engine.Rendering;

/// <summary>Owns Forge GPU resources addressed by stable asset keys for one Forge context.</summary>
public sealed class ForgeAssetCache : IDisposable
{
    private readonly Dictionary<string, ForgeMesh> _meshes = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, ForgeTexture> _textures = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, ForgeMaterial> _materials = new(StringComparer.OrdinalIgnoreCase);
    private bool _disposed;

    /// <summary>Registers an uploaded mesh. The cache takes ownership of the resource.</summary>
    public void RegisterMesh(string key, ForgeMesh mesh) => Register(_meshes, key, mesh);
    /// <summary>Registers an uploaded texture. The cache takes ownership of the resource.</summary>
    public void RegisterTexture(string key, ForgeTexture texture) => Register(_textures, key, texture);
    /// <summary>Registers a material. The cache takes ownership of the resource.</summary>
    public void RegisterMaterial(string key, ForgeMaterial material) => Register(_materials, key, material);
    /// <summary>Gets a mesh, or null while the asset has not been uploaded.</summary>
    public ForgeMesh? GetMesh(string? key) => Get(_meshes, key);
    /// <summary>Gets a material, or null while the asset has not been uploaded.</summary>
    public ForgeMaterial? GetMaterial(string? key) => Get(_materials, key);

    private void Register<T>(Dictionary<string, T> resources, string key, T resource) where T : ForgeObject
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(resource);
        if (resources.Remove(key, out var previous)) previous.Dispose();
        resources.Add(key, resource);
    }

    private static T? Get<T>(IReadOnlyDictionary<string, T> resources, string? key) where T : ForgeObject =>
        !string.IsNullOrWhiteSpace(key) && resources.TryGetValue(key, out var resource) ? resource : null;

    /// <summary>Disposes every resource registered in the cache.</summary>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        foreach (var resource in _meshes.Values) resource.Dispose();
        foreach (var resource in _textures.Values) resource.Dispose();
        foreach (var resource in _materials.Values) resource.Dispose();
        _meshes.Clear(); _textures.Clear(); _materials.Clear();
    }
}
