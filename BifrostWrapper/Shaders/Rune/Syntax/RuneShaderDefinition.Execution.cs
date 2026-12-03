using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

namespace IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;

public partial class RuneShaderDefinition
{
    private const string FullscreenVertex = """
        struct RuneFullscreenOutput { float4 position : SV_Position; float2 uv : TEXCOORD0; };
        RuneFullscreenOutput main(float3 p : POSITION, float2 uv : TEXCOORD0)
        {
            RuneFullscreenOutput result; result.position = float4(p.xy, 0, 1); result.uv = uv; return result;
        }
        """;

    private static ShaderRenderTargetDefinition ParseTarget(string[] lines, ref int index, string header)
    {
        var name = UnwrapQuotedString(header["RenderTarget".Length..].Trim());
        ExpectLine(ReadNextContentLine(lines,ref index),"{");
        ForgeRenderTargetColorFormat[] colors = [ForgeRenderTargetColorFormat.Rgba8];
        var depth = ForgeRenderTargetDepthFormat.Depth32FloatStencil8;
        uint samples = 1, width = 0, height = 0; float scale = 1;
        var storage = false;
        while (true)
        {
            var line = ReadNextContentLine(lines,ref index); if (line == "}") break;
            var tokens = StateTokens(line);
            switch (tokens[0])
            {
                case "ColorFormats":
                    colors = tokens.Length == 2 && tokens[1] == "None" ? [] : tokens.Skip(1).Select(StateEnum<ForgeRenderTargetColorFormat>).ToArray();
                    if (tokens.Length < 2) throw new FormatException("ColorFormats requires formats or None.");
                    break;
                case "DepthFormat" when tokens.Length == 2: depth = StateEnum<ForgeRenderTargetDepthFormat>(tokens[1]); break;
                case "Samples" when tokens.Length == 2: samples = uint.Parse(tokens[1],CultureInfo.InvariantCulture); break;
                case "Storage" when tokens.Length == 2: storage = StateBool(tokens[1]); break;
                case "Scale" when tokens.Length == 2: scale = float.Parse(tokens[1],CultureInfo.InvariantCulture); break;
                case "Size" when tokens.Length == 2 && tokens[1] == "Viewport": width = height = 0; break;
                case "Size" when tokens.Length == 3:
                    width = uint.Parse(tokens[1],CultureInfo.InvariantCulture); height = uint.Parse(tokens[2],CultureInfo.InvariantCulture);
                    if (width == 0 || height == 0) throw new FormatException("Fixed target dimensions must be positive.");
                    break;
                default: throw new FormatException($"Invalid RenderTarget declaration `{line}`.");
            }
        }
        return new ShaderRenderTargetDefinition(name,colors,depth,samples,width,height,scale,storage);
    }

    private static bool TryParseExecution(string line, ShaderPassExecution current, out ShaderPassExecution result)
    {
        var tokens = StateTokens(line); result = current;
        if (tokens.Length == 0) return false;
        var value = line[tokens[0].Length..].Trim().TrimStart('=').Trim();
        result = tokens[0] switch
        {
            "Target" => current with { Target = value == "Window" ? "Window" : UnwrapQuotedString(value) },
            "Order" => current with { Order = int.Parse(value,CultureInfo.InvariantCulture) },
            "Draw" => current with { Draw = StateEnum<ShaderPassDrawMode>(value) },
            "OutputColor" => current with { OutputColorIndex = uint.Parse(value,CultureInfo.InvariantCulture) },
            "InputDepth" => current with { InputDepth = UnwrapQuotedString(value) },
            "ColorLoad" => current with { ColorLoad = StateEnum<ForgeAttachmentLoadOperation>(value) },
            "DepthLoad" => current with { DepthLoad = StateEnum<ForgeAttachmentLoadOperation>(value) },
            "StencilLoad" => current with { StencilLoad = StateEnum<ForgeAttachmentLoadOperation>(value) },
            "ColorStore" => current with { ColorStore = StateEnum<ForgeAttachmentStoreOperation>(value) },
            "DepthStore" => current with { DepthStore = StateEnum<ForgeAttachmentStoreOperation>(value) },
            "StencilStore" => current with { StencilStore = StateEnum<ForgeAttachmentStoreOperation>(value) },
            "ClearDepth" => current with { ClearDepth = float.Parse(value,CultureInfo.InvariantCulture) },
            "ClearStencil" => current with { ClearStencil = uint.Parse(value,CultureInfo.InvariantCulture) },
            _ => current
        };
        if (tokens[0] == "Threads" && tokens.Length == 4)
        {
            result = current with { ThreadsX = uint.Parse(tokens[1],CultureInfo.InvariantCulture), ThreadsY = uint.Parse(tokens[2],CultureInfo.InvariantCulture), ThreadsZ = uint.Parse(tokens[3],CultureInfo.InvariantCulture) }; return true;
        }
        if (tokens[0] == "Dispatch")
        {
            if (value == "Auto") result = current with { DispatchAuto = true };
            else if (tokens.Length == 4) result = current with { DispatchAuto = false, GroupsX = uint.Parse(tokens[1],CultureInfo.InvariantCulture), GroupsY = uint.Parse(tokens[2],CultureInfo.InvariantCulture), GroupsZ = uint.Parse(tokens[3],CultureInfo.InvariantCulture) };
            else throw new FormatException("Dispatch requires Auto or three group counts.");
            return true;
        }
        if (tokens[0] is "InputColor" or "InputIds")
        {
            var match = Regex.Match(value,"^\"([^\"]+)\"(?:\\s+(\\d+))?$");
            if (!match.Success) throw new FormatException("InputColor requires a quoted target and optional attachment index.");
            var attachment = match.Groups[2].Success ? uint.Parse(match.Groups[2].Value,CultureInfo.InvariantCulture) : 0;
            result = tokens[0] == "InputIds" ? current with { InputIds = match.Groups[1].Value, InputIdsIndex = attachment } : current with { InputColor = match.Groups[1].Value, InputColorIndex = attachment };
            return true;
        }
        return !ReferenceEquals(result,current);
    }

    private static void WriteTarget(StringBuilder builder, ShaderRenderTargetDefinition target)
    {
        builder.AppendLine($"    RenderTarget \"{target.Name}\"\n    {{");
        builder.AppendLine(target.Width == 0 ? "        Size Viewport" : $"        Size {target.Width} {target.Height}");
        builder.AppendLine(FormattableString.Invariant($"        Scale {target.Scale:R}"));
        builder.AppendLine($"        ColorFormats {(target.ColorFormats.Count == 0 ? "None" : string.Join(" ",target.ColorFormats))}");
        builder.AppendLine($"        DepthFormat {target.DepthFormat}\n        Samples {target.Samples}\n        Storage {(target.Storage ? "On" : "Off")}\n    }}");
    }

    private static void WriteExecution(StringBuilder builder, ShaderPassExecution execution)
    {
        builder.AppendLine($"        Target \"{execution.Target}\"\n        Order {execution.Order}\n        Draw {execution.Draw}");
        if (execution.Draw == ShaderPassDrawMode.Compute)
        {
            builder.AppendLine($"        OutputColor {execution.OutputColorIndex}\n        Threads {execution.ThreadsX} {execution.ThreadsY} {execution.ThreadsZ}");
            builder.AppendLine(execution.DispatchAuto ? "        Dispatch Auto" : $"        Dispatch {execution.GroupsX} {execution.GroupsY} {execution.GroupsZ}");
        }
        if (execution.InputColor is not null) builder.AppendLine($"        InputColor \"{execution.InputColor}\" {execution.InputColorIndex}");
        if (execution.InputIds is not null) builder.AppendLine($"        InputIds \"{execution.InputIds}\" {execution.InputIdsIndex}");
        if (execution.InputDepth is not null) builder.AppendLine($"        InputDepth \"{execution.InputDepth}\"");
        builder.AppendLine($"        ColorLoad {execution.ColorLoad}\n        DepthLoad {execution.DepthLoad}\n        StencilLoad {execution.StencilLoad}");
        builder.AppendLine($"        ColorStore {execution.ColorStore}\n        DepthStore {execution.DepthStore}\n        StencilStore {execution.StencilStore}");
        builder.AppendLine(FormattableString.Invariant($"        ClearDepth {execution.ClearDepth:R}\n        ClearStencil {execution.ClearStencil}"));
    }
}
