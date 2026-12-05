namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>A native indexed mesh. Queued native frames keep its data alive after disposal.</summary>
public sealed class ForgeMesh : ForgeObject
{
    internal ForgeMesh(ulong handle, ForgeContext context) : base(handle, context) { }
}
