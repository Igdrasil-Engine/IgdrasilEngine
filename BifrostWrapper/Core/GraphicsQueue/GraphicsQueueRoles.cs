namespace IgdrasilEngine.Engine.Bifrost.Core.GraphicsQueue;

/// <summary>
/// Describes the intended responsibilities of a graphics queue.
/// </summary>
[Flags]
public enum GraphicsQueueRoles
{
    None = 0,
    Graphics = 1 << 0,
    Compute = 1 << 1,
    Transfer = 1 << 2,
    Present = 1 << 3,
    SparseBinding = 1 << 4
}
