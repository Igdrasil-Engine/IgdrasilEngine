using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilLogging.Engine.Logging;

namespace IgdrasilEngine.Engine.Runtime;

/// <summary>Window, device selection and timing policy for the Forge game host.</summary>
public sealed record GameApplicationOptions
{
    /// <summary>Options passed to the Forge window.</summary>
    public ForgeWindowOptions Window { get; init; } = new();
    /// <summary>Optional device-name substring for the default Vulkan factory.</summary>
    public string? DeviceName { get; init; }
    /// <summary>Enables Vulkan validation in the default context factory.</summary>
    public bool EnableValidation { get; init; }
    /// <summary>Maximum variable update delta in seconds, excluding initialization.</summary>
    public float MaxDeltaSeconds { get; init; } = 0.25f;
    /// <summary>Sleep duration when a window cannot currently acquire a frame.</summary>
    public int SuspendedDelayMilliseconds { get; init; } = 10;
    /// <summary>Optional factory shared by task and scene logging.</summary>
    public Func<string, ILogger>? LoggerFactory { get; init; }
}
