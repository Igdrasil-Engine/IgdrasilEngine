using IgdrasilEngine.Engine.Bifrost.Core.DeviceSessions;
using IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;
using IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice;
using IgdrasilEngine.Engine.Bifrost.Core.RenderPaths;
using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Window;
using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine.Bifrost.Core;

/// <summary>
/// Defines a render backend capable of creating a logical device and optional window presentation contexts.
/// </summary>
public interface IRenderBackend
{
    string Name { get; }

    // ReSharper disable once InconsistentNaming
    GraphicsAPI WindowGraphicsAPI { get; }

    /// <summary>
    /// Gets the active device session created for the backend, if available.
    /// </summary>
    RenderDeviceSession? DeviceSession { get; }

    ILogicalDevice? LogicalDevice { get; }

    /// <summary>
    /// Gets the shader compilers registered for this backend.
    /// </summary>
    IShaderCompilerLibrary ShaderCompilers { get; }

    /// <summary>
    /// Gets the render paths published by this backend for high-level orchestration.
    /// </summary>
    IReadOnlyList<RenderPathDescriptor> RenderPaths { get; }

    /// <summary>
    /// Initializes the backend-specific bootstrap objects such as API handles, instances, or native contexts.
    /// </summary>
    /// <param name="properties">The load configuration for the backend session.</param>
    void InitializeBackend(LoadProperties properties);

    /// <summary>
    /// Discovers the physical devices currently visible to the initialized backend.
    /// </summary>
    /// <returns>The discovered physical devices.</returns>
    IReadOnlyList<IPhysicalDevice> DiscoverPhysicalDevices();

    /// <summary>
    /// Creates a device session from a selected physical device and logical-device options.
    /// </summary>
    /// <param name="request">The device-session creation request.</param>
    /// <returns>The created device session.</returns>
    RenderDeviceSession CreateDeviceSession(RenderDeviceSessionCreateRequest request);

    /// <summary>
    /// Activates the created device session inside the backend.
    /// </summary>
    /// <param name="deviceSession">The device session to activate.</param>
    void ActivateDeviceSession(RenderDeviceSession deviceSession);

    /// <summary>
    /// Loads the backend and creates the primary device state.
    /// </summary>
    /// <param name="properties">The load configuration for the backend session.</param>
    void Load(LoadProperties properties);

    /// <summary>
    /// Creates a presentation context for the specified window when the backend supports window presentation.
    /// </summary>
    /// <param name="window">The window that should be attached to the backend presentation layer.</param>
    /// <returns>The created presentation context, or <see langword="null"/> when presentation is not supported.</returns>
    IRenderPresentationContext? CreatePresentationContext(RenderWindow window);

    /// <summary>
    /// Unloads the backend and releases its device state.
    /// </summary>
    void Unload();
}
