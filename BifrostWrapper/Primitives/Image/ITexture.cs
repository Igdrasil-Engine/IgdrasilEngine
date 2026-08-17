using System.Diagnostics.CodeAnalysis;

namespace IgdrasilEngine.Engine.Bifrost.Primitives.Image;

/// <summary>
/// Represents a texture interface, providing core functionalities for handling textures in a graphics pipeline.
/// </summary>
public interface ITexture : IDisposable, IPointable<uint>
{
    /// <summary>
    /// Gets the width of the texture in pixels.
    /// </summary>
    /// <remarks>
    /// The value represents the horizontal dimension of the texture and is typically used for layout
    /// calculations or rendering operations within a graphics pipeline.
    /// </remarks>
    public uint Width { get; }

    /// <summary>
    /// Gets the height of the texture in pixels.
    /// </summary>
    /// <remarks>
    /// The value represents the vertical dimension of the texture and is typically used for layout
    /// calculations or rendering operations within a graphics pipeline.
    /// </remarks>
    public uint Height { get; }

    /// <summary>
    /// Gets the collection of texture parameters associated with the texture.
    /// </summary>
    /// <remarks>
    /// This property provides access to a list of parameters that define various characteristics
    /// and configuration settings for the texture. These parameters can include attributes
    /// such as filtering modes, wrap modes, and other metadata relevant to texture rendering operations.
    /// </remarks>
    public List<TextureParameters> Parameters { get; }

    /// <summary>
    /// Attempts to retrieve the value of a specific texture parameter.
    /// </summary>
    /// <typeparam name="T">The type of the parameter value to be retrieved.</typeparam>
    /// <param name="parameter">The texture parameter to be queried.</param>
    /// <param name="value">The variable that will contain the retrieved value if the operation is successful.</param>
    /// <returns>True if the parameter is successfully retrieved; otherwise, False.</returns>
    public bool TryGetParameter<T>(TextureParameters parameter, [NotNullWhen(true)] out T value);

    /// <summary>
    /// Attempts to set the value of a specific texture parameter.
    /// </summary>
    /// <typeparam name="T">The type of the parameter value to be set.</typeparam>
    /// <param name="parameter">The texture parameter to be updated.</param>
    /// <param name="value">The value to be set for the specified parameter.</param>
    /// <returns>True if the parameter is successfully set; otherwise, False.</returns>
    public bool TrySetParameter<T>(TextureParameters parameter, T value);
}