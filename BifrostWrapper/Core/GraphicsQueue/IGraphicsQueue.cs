namespace IgdrasilEngine.Engine.Bifrost.Core.GraphicsQueue;

public interface IGraphicsQueue
{
    /// <summary>
    /// Queue family index used during logical device creation.
    /// </summary>
    public uint FamilyIndex { get; }

    /// <summary>
    /// Queue index within the selected queue family.
    /// </summary>
    public uint QueueIndex { get; }

    /// <summary>
    /// Roles assigned to this queue by the backend.
    /// </summary>
    public GraphicsQueueRoles Roles { get; }
}
