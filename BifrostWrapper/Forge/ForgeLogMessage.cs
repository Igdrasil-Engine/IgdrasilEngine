namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>A managed copy of a native message; no native string pointers escape the callback.</summary>
public sealed record ForgeLogMessage(ForgeLogLevel Level, string Category, string Message, string File, uint Line);
