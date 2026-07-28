using System.Globalization;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Render;
using IgdrasilEngine.Engine.Render.UI.Documents;
using IgdrasilEngine.Engine.Render.UI.Documents.Elements;
using IgdrasilEngine.Engine.Render.UI.Layout;
using IgdrasilEngine.Engine.Render.UI.Runtime;
using IgdrasilEngine.Engine.Render.UI.Styles;

namespace IgdrasilEngine.Engine.Render.UI.Rendering;

public sealed class UiRenderTreeBuilder
{
    public IReadOnlyList<IUiRenderCommand> Build(UiRuntime runtime, int width, int height, bool pixelSnap)
    {
        var commands = new List<IUiRenderCommand>();
        var root = new UiRect(0, 0, width, height);
        Layout(runtime, runtime.Document, root, pixelSnap);
        Emit(runtime, runtime.Document, commands);
        return commands;
    }

    private static void Layout(UiRuntime runtime, Element element, UiRect rect, bool pixelSnap)
    {
        if (pixelSnap)
            rect = new UiRect(MathF.Round(rect.X), MathF.Round(rect.Y), MathF.Round(rect.Width), MathF.Round(rect.Height));

        runtime.Layout.SetBox(element, rect);

        if (element is not ContainerElement container || container.Children.Count == 0)
            return;

        var style = runtime.Styles.Get(element);
        var padding = ReadFloat(style, StyleProperty.Padding, 0);
        var gap = ReadFloat(style, StyleProperty.Gap, 0);
        var x = rect.X + padding;
        var y = rect.Y + padding;
        var innerWidth = MathF.Max(0, rect.Width - padding * 2);

        foreach (var child in container.Children)
        {
            var childStyle = runtime.Styles.Get(child);
            var childHeight = ReadFloat(childStyle, StyleProperty.Height, child is TextElement ? ReadFloat(childStyle, StyleProperty.FontSize, 16) * 1.25f : 0);
            var childWidth = ReadFloat(childStyle, StyleProperty.Width, innerWidth);
            if (child is ContainerElement && childHeight <= 0)
                childHeight = EstimateContainerHeight(childStyle, child as ContainerElement);

            Layout(runtime, child, new UiRect(x, y, childWidth, childHeight), pixelSnap);
            y += childHeight + gap;
        }
    }

    private static float EstimateContainerHeight(ComputedStyle style, ContainerElement? container)
    {
        var explicitHeight = ReadFloat(style, StyleProperty.Height, 0);
        if (explicitHeight > 0) return explicitHeight;
        return MathF.Max(0, (container?.Children.Count ?? 0) * 24);
    }

    private static void Emit(UiRuntime runtime, Element element, List<IUiRenderCommand> commands)
    {
        var style = runtime.Styles.Get(element);
        var rect = runtime.Layout.GetBox(element);
        var opacity = ReadFloat(style, StyleProperty.Opacity, 1);

        if (TryReadColor(style, StyleProperty.BackgroundColor, out var background) && background.W > 0)
            commands.Add(new UiDrawRectCommand(element, rect, background, opacity));

        switch (element)
        {
            case TextElement text:
                commands.Add(new UiDrawTextCommand(
                    element,
                    rect,
                    text.Text,
                    ReadString(style, StyleProperty.FontFamily),
                    ReadFloat(style, StyleProperty.FontSize, 16),
                    TryReadColor(style, StyleProperty.Color, out var color) ? color : Colors.White,
                    opacity
                ));
                break;
            case ImageElement { Source: { Length: > 0 } source }:
                commands.Add(new UiDrawImageCommand(element, rect, source, opacity));
                break;
        }

        if (element is not ContainerElement container) return;
        foreach (var child in container.Children)
            Emit(runtime, child, commands);
    }

    private static string? ReadString(ComputedStyle style, StyleProperty property) =>
        style.TryGetValue(property, out var value) ? value?.ToString() : null;

    private static float ReadFloat(ComputedStyle style, StyleProperty property, float fallback)
    {
        if (!style.TryGetValue(property, out var value) || value == null)
            return fallback;

        return value switch
        {
            float f => f,
            double d => (float)d,
            int i => i,
            string s => ParseFloat(s, fallback),
            _ => fallback
        };
    }

    private static float ParseFloat(string value, float fallback)
    {
        value = value.Trim();
        if (value.EndsWith("px", StringComparison.OrdinalIgnoreCase))
            value = value[..^2];
        return float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result)
            ? result
            : fallback;
    }

    private static bool TryReadColor(ComputedStyle style, StyleProperty property, out FVector4 color)
    {
        color = Colors.Transparent;
        if (!style.TryGetValue(property, out var value) || value == null)
            return false;

        switch (value)
        {
            case FVector4 vector:
                color = vector;
                return true;
            case string text:
                return TryParseColor(text, out color);
            default:
                return false;
        }
    }

    private static bool TryParseColor(string value, out FVector4 color)
    {
        value = value.Trim();
        color = value.ToLowerInvariant() switch
        {
            "transparent" => Colors.Transparent,
            "white" => Colors.White,
            "black" => Colors.Black,
            "red" => Colors.Red,
            "green" => Colors.Green,
            "blue" => Colors.Blue,
            "gray" or "grey" => Colors.Gray,
            "yellow" => Colors.Yellow,
            "cyan" => Colors.Cyan,
            "magenta" => Colors.Magenta,
            _ => Colors.Transparent
        };

        if (color.W > 0 || value.Equals("transparent", StringComparison.OrdinalIgnoreCase))
            return true;

        if (value.Length is not 7 and not 9 || value[0] != '#')
            return false;

        if (!int.TryParse(value[1..3], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var ri) ||
            !int.TryParse(value[3..5], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var gi) ||
            !int.TryParse(value[5..7], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var bi))
            return false;

        var ai = 255;
        if (value.Length == 9 &&
            !int.TryParse(value[7..9], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ai))
            return false;

        var r = ri / 255f;
        var g = gi / 255f;
        var b = bi / 255f;
        var a = ai / 255f;
        color = new FVector4(r, g, b, a);
        return true;
    }
}
