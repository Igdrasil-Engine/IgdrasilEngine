using System.Globalization;
using System.Text;
using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

namespace IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;

public partial class RuneShaderDefinition
{
    private static ShaderRenderState ParseRenderState(string[] lines, ref int index, string line, ShaderRenderState state)
    {
        var tokens = StateTokens(line);
        if (tokens.Length == 1 && tokens[0] == "Stencil")
        {
            ExpectLine(ReadNextContentLine(lines, ref index), "{");
            var front = state.StencilFront; var back = state.StencilBack;
            while (true)
            {
                var item = ReadNextContentLine(lines, ref index);
                if (item == "}") break;
                if (item is "Front" or "Back")
                {
                    var face = item == "Front" ? front : back;
                    ExpectLine(ReadNextContentLine(lines, ref index), "{");
                    while (true)
                    {
                        var operation = ReadNextContentLine(lines, ref index);
                        if (operation == "}") break;
                        face = ParseStencil(operation, face);
                    }
                    if (item == "Front") front = face; else back = face;
                }
                else { front = ParseStencil(item, front); back = ParseStencil(item, back); }
            }
            return state with { StencilTest = true, StencilFront = front, StencilBack = back };
        }
        if (tokens.Length == 3 && tokens[0] == "DepthBounds")
            return state with { DepthBoundsTest = true, MinDepthBounds = float.Parse(tokens[1], CultureInfo.InvariantCulture), MaxDepthBounds = float.Parse(tokens[2], CultureInfo.InvariantCulture) };
        if (tokens.Length != 2) throw new FormatException($"Invalid Rune render state `{line}`.");
        return tokens[0] switch
        {
            "DepthTest" => state with { DepthTest = StateBool(tokens[1]) },
            "DepthWrite" => state with { DepthWrite = StateBool(tokens[1]) },
            "DepthCompare" => state with { DepthCompare = StateEnum<CompareOperation>(tokens[1]) },
            "DepthTexture" => state with { UsesDepthTexture = StateBool(tokens[1]) },
            "ColorAttachments" => state with { ColorAttachmentCount = uint.Parse(tokens[1],CultureInfo.InvariantCulture) },
            "Samples" => state with { Samples = uint.Parse(tokens[1],CultureInfo.InvariantCulture) },
            "DepthBoundsTest" => state with { DepthBoundsTest = StateBool(tokens[1]) },
            "StencilTest" => state with { StencilTest = StateBool(tokens[1]) },
            _ => throw new FormatException($"Unknown Rune render state `{tokens[0]}`.")
        };
    }
    private static ShaderStencilState ParseStencil(string line, ShaderStencilState state)
    {
        var tokens = StateTokens(line);
        if (tokens.Length != 2) throw new FormatException($"Invalid stencil declaration `{line}`.");
        static uint Mask(string text) => text.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
            ? uint.Parse(text[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture) : uint.Parse(text, CultureInfo.InvariantCulture);
        return tokens[0] switch
        {
            "Ref" => state with { Reference = Mask(tokens[1]) },
            "ReadMask" => state with { ReadMask = Mask(tokens[1]) },
            "WriteMask" => state with { WriteMask = Mask(tokens[1]) },
            "Compare" => state with { Compare = StateEnum<CompareOperation>(tokens[1]) },
            "Fail" => state with { Fail = StateEnum<StencilOperation>(tokens[1]) },
            "Pass" => state with { Pass = StateEnum<StencilOperation>(tokens[1]) },
            "DepthFail" => state with { DepthFail = StateEnum<StencilOperation>(tokens[1]) },
            _ => throw new FormatException($"Unknown stencil operation `{tokens[0]}`.")
        };
    }
    private static string[] StateTokens(string line) => line.Replace("=", " ", StringComparison.Ordinal).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
    private static bool StateBool(string value) => value.ToLowerInvariant() switch
    {
        "on" or "true" => true, "off" or "false" => false,
        _ => throw new FormatException($"Expected On/Off or true/false, received `{value}`.")
    };
    private static T StateEnum<T>(string value) where T : struct, Enum => Enum.TryParse<T>(value, true, out var result) && Enum.IsDefined(result)
        ? result : throw new FormatException($"Invalid {typeof(T).Name} `{value}`.");

    private static void WriteRenderState(StringBuilder builder, ShaderRenderState state)
    {
        static string Flag(bool value) => value ? "On" : "Off";
        builder.AppendLine($"        DepthTest {Flag(state.DepthTest)}");
        builder.AppendLine($"        DepthWrite {Flag(state.DepthWrite)}");
        builder.AppendLine($"        DepthCompare {state.DepthCompare}");
        builder.AppendLine($"        DepthTexture {Flag(state.UsesDepthTexture)}");
        if (state.ColorAttachmentCount != 0) builder.AppendLine($"        ColorAttachments {state.ColorAttachmentCount}");
        if (state.Samples != 0) builder.AppendLine($"        Samples {state.Samples}");
        builder.AppendLine(FormattableString.Invariant($"        DepthBounds {state.MinDepthBounds:R} {state.MaxDepthBounds:R}"));
        builder.AppendLine($"        DepthBoundsTest {Flag(state.DepthBoundsTest)}");
        builder.AppendLine("        Stencil"); builder.AppendLine("        {");
        WriteStencil("Front", state.StencilFront); WriteStencil("Back", state.StencilBack);
        builder.AppendLine("        }"); builder.AppendLine($"        StencilTest {Flag(state.StencilTest)}");

        void WriteStencil(string name, ShaderStencilState face)
        {
            builder.AppendLine($"            {name}"); builder.AppendLine("            {");
            builder.AppendLine($"                Ref {face.Reference}"); builder.AppendLine($"                ReadMask {face.ReadMask}"); builder.AppendLine($"                WriteMask {face.WriteMask}");
            builder.AppendLine($"                Compare {face.Compare}"); builder.AppendLine($"                Fail {face.Fail}");
            builder.AppendLine($"                Pass {face.Pass}"); builder.AppendLine($"                DepthFail {face.DepthFail}"); builder.AppendLine("            }");
        }
    }
}
