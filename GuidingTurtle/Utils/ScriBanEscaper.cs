namespace GuidingTurtle.Utils;

/// <summary>
/// Utility for escaping content to be safely used in Scriban templates.
/// Prevents template syntax patterns from being interpreted as template expressions.
/// </summary>
public static class ScriBanEscaper
{
    /// <summary>
    /// Escapes special Scriban template syntax patterns in the given text.
    /// </summary>
    /// <param name="text">The text to escape</param>
    /// <returns>Escaped text safe for Scriban template rendering</returns>
    public static string Escape(string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;

        return text
            .Replace("{{", "{ {", StringComparison.Ordinal)
            .Replace("{%", "{ %", StringComparison.Ordinal)
            .Replace("%}", "% }", StringComparison.Ordinal)
            .Replace("}}", "} }", StringComparison.Ordinal);
    }
}
