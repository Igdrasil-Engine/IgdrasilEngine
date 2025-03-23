namespace IgdrasilEngine.Engine.Runtime;

public static class Debug
{
    public static void LogInfo(string message) => Console.WriteLine($"[INFO] {message}");
    public static void LogWarning(string message) => Console.WriteLine($"[WARN] {message}");
    public static void LogError(string message) => Console.WriteLine($"[ERROR] {message}");
}