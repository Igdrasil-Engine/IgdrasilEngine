namespace IgdrasilEngine.Editor.Build;

internal static class BuildTarget
{
    public static bool IsLinux(string? runtimeIdentifier) =>
        runtimeIdentifier == "linux-x64" || (runtimeIdentifier is null && OperatingSystem.IsLinux());

    public static void Validate(string? runtimeIdentifier)
    {
        if (runtimeIdentifier is not null && runtimeIdentifier is not ("win-x64" or "linux-x64"))
            throw new ArgumentException($"Unsupported build target '{runtimeIdentifier}'. Supported targets: win-x64, linux-x64.");
    }
}
