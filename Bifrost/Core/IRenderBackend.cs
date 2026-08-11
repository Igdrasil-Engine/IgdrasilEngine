using IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;
using IgdrasilEngine.Engine.Bifrost.Window;
using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine.Bifrost.Core;

/// <summary>
/// Defines a render backend capable of creating a logical device and optional window presentation contexts.
/// </summary>
public interface IRenderBackend
{
    string Name { get; }
    SupportedRenderFeatures Features { get; }
    // ReSharper disable once InconsistentNaming
    GraphicsAPI WindowGraphicsAPI { get; }
    
    ILogicalDevice? LogicalDevice { get; }
    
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
