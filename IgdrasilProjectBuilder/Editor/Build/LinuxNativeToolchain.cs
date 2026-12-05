using System.Diagnostics;

namespace IgdrasilEngine.Editor.Build;

internal static class LinuxNativeToolchain
{
    public static async Task<string> PathAsync(string path, string? distribution, CancellationToken cancellationToken)
    {
        var fullPath = Path.GetFullPath(path);
        if (!OperatingSystem.IsWindows()) return fullPath;
        using var process = new Process
        {
            StartInfo = new ProcessStartInfo("wsl.exe")
            {
                RedirectStandardOutput = true, RedirectStandardError = true,
                UseShellExecute = false, CreateNoWindow = true
            }
        };
        foreach (var argument in WslArguments(distribution).Concat(new[] { "--exec", "wslpath", "-a", "-u", fullPath }))
            process.StartInfo.ArgumentList.Add(argument);
        process.Start();
        var output = process.StandardOutput.ReadToEndAsync(cancellationToken);
        var error = process.StandardError.ReadToEndAsync(cancellationToken);
        try { await process.WaitForExitAsync(cancellationToken); }
        catch (OperationCanceledException)
        {
            if (!process.HasExited) process.Kill(entireProcessTree: true);
            throw;
        }
        var translated = (await output).Trim();
        var diagnostic = await error;
        if (process.ExitCode != 0 || string.IsNullOrWhiteSpace(translated))
            throw new InvalidOperationException($"WSL could not translate '{fullPath}'. Install/configure a Linux distribution and set wslDistribution if needed. {diagnostic}");
        return translated;
    }

    public static Task RunAsync(string command, IReadOnlyList<string> arguments, string workingDirectory,
        string? distribution, IProgress<string>? progress, CancellationToken cancellationToken)
    {
        if (OperatingSystem.IsLinux())
            return ProcessRunner.RunAsync(command, arguments, workingDirectory, progress, cancellationToken);
        if (!OperatingSystem.IsWindows())
            throw new PlatformNotSupportedException("Linux native compilation requires Linux or Windows with WSL.");
        return ProcessRunner.RunAsync("wsl.exe", [.. WslArguments(distribution), "--exec", command, .. arguments],
            workingDirectory, progress, cancellationToken);
    }

    private static string[] WslArguments(string? distribution) =>
        string.IsNullOrWhiteSpace(distribution) ? [] : ["--distribution", distribution];
}
