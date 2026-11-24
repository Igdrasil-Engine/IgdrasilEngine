namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>A failure reported by the native Bifrost Forge bridge.</summary>
public sealed class ForgeException(string message) : InvalidOperationException(message);
