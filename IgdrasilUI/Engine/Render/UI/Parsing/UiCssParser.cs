using IgdrasilEngine.Engine.Render.UI.Styles;

namespace IgdrasilEngine.Engine.Render.UI.Parsing;

public static class UiCssParser
{
    public static StyleSheet ParseStyleSheet(string css)
    {
        var sheet = new StyleSheet();
        AppendTo(sheet, css);
        return sheet;
    }

    public static void AppendTo(StyleSheet sheet, string css)
    {
        css = StripComments(css);
        var position = 0;

        while (position < css.Length)
        {
            SkipWhiteSpace(css, ref position);
            if (position >= css.Length) break;

            var selectorStart = position;
            var blockStart = css.IndexOf('{', position);
            if (blockStart < 0)
                throw new UiParseException("Expected style rule block", selectorStart);

            var selectorText = css[selectorStart..blockStart].Trim();
            if (selectorText.Length == 0)
                throw new UiParseException("Expected selector", selectorStart);

            var blockEnd = FindBlockEnd(css, blockStart);
            var declarationText = css[(blockStart + 1)..blockEnd].Trim();
            var style = Style.Parse(declarationText);

            foreach (var selector in selectorText.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                sheet.AddRule(selector, style.Clone());

            position = blockEnd + 1;
        }
    }

    private static int FindBlockEnd(string css, int blockStart)
    {
        var quote = '\0';
        for (var i = blockStart + 1; i < css.Length; i++)
        {
            var ch = css[i];
            if (quote != '\0')
            {
                if (ch == quote) quote = '\0';
                continue;
            }

            if (ch is '"' or '\'')
            {
                quote = ch;
                continue;
            }

            if (ch == '}') return i;
        }

        throw new UiParseException("Unclosed style rule block", blockStart);
    }

    private static string StripComments(string text)
    {
        while (true)
        {
            var start = text.IndexOf("/*", StringComparison.Ordinal);
            if (start < 0) return text;

            var end = text.IndexOf("*/", start + 2, StringComparison.Ordinal);
            if (end < 0)
                throw new UiParseException("Unclosed CSS comment", start);

            text = text.Remove(start, end + 2 - start);
        }
    }

    private static void SkipWhiteSpace(string text, ref int position)
    {
        while (position < text.Length && char.IsWhiteSpace(text[position]))
            position++;
    }
}
