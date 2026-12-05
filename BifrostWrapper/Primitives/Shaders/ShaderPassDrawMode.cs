namespace IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

/// <summary>Execution mode for an automatically scheduled shader pass.</summary>
public enum ShaderPassDrawMode
{
    /// <summary>Calls the application's scene drawing callback.</summary>
    Scene,
    /// <summary>Draws the pipeline's clip-space fullscreen triangle.</summary>
    Fullscreen,
    /// <summary>Dispatches a compute stage outside graphics rendering.</summary>
    Compute
}
