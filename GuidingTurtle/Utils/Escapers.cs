using System.Diagnostics.CodeAnalysis;
using System.Web;
using Microsoft.Scripting.Runtime;

namespace GuidingTurtle.Utils
{
    /// <summary>
    /// Utility for escaping content to be safely used in Scriban templates.
    /// Prevents template syntax patterns from being interpreted as template expressions.
    /// </summary>
    public static class Escapers
    {
        /// <summary>
        /// Escapes special Scriban template syntax patterns in the given text.
        /// </summary>
        /// <param name="text">The text to escape</param>
        /// <returns>Escaped text safe for Scriban template rendering</returns>
        public static string EscapeScriban(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            return text
                .Replace("{{", "{ {", StringComparison.Ordinal)
                .Replace("{%", "{ %", StringComparison.Ordinal)
                .Replace("%}", "% }", StringComparison.Ordinal)
                .Replace("}}", "} }", StringComparison.Ordinal);
        }


        /// <summary>
        /// Sanitizes a string to be used as a URL or file path segment.
        /// Replaces or removes characters that are unsafe for URLs/paths.\
        /// </summary>
        /// <param name="path">The string to sanitize</param>
        /// <returns>Sanitized string safe for use in URLs/paths</returns>
        public static string SanitizePath(string path)
        {
            return path.Replace('<', '_')
                .Replace('>', '_')
                .Replace('.', '_')
                .Replace(' ', '-')
                .Replace('/', '-')
                .Replace('\\', '-')
                .ToLower();
        }

        internal static string EscapeMarkdown(string text) => HttpUtility.HtmlEncode(text);
    }
}
