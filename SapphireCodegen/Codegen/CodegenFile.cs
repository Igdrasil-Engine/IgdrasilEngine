using IgdrasilLogging.Engine.Logging;
using Scriban;
using Scriban.Parsing;

namespace SapphireCodegen.Codegen;

public class CodegenFile(
    string filepath, 
    Dictionary<string, object> moduleParameters, 
    Dictionary<string, object> pathParameters,
    ILogger codegenLogger,
    ILogger ioLogger
) : ICodegen
{
    private static readonly ParserOptions ParserOptions = new();
    private static readonly LexerOptions LexerOptions = new()
    {
        Lang = ScriptLang.Liquid,
        EnableIncludeImplicitString = true,
        // TryMatchCustomToken = CustomTokens,
    };
    
    public async Task GenerateCode()
    {
        try
        {
            ioLogger.Info($"Generating code for file: {filepath}");

            var templateText = await File.ReadAllTextAsync(filepath);
            var template = Template.Parse(templateText, filepath, ParserOptions, LexerOptions);
            if (template.HasErrors)
            {
                codegenLogger.Error($"Failed to generate code for file: {filepath}");
                codegenLogger.Error($"Template parsing errors:\n{string.Join("\n", template.Messages)}");
                return;
            }

            var rootVariantName = Path.GetFileNameWithoutExtension(filepath);
            var configFile = Path.ChangeExtension(filepath, ".yml");
            if (File.Exists(configFile))
            {
                ioLogger.Debug($"Found variant configuration file at {configFile}, loading variants.");
                var config = YamlConfig.LoadFromFile(configFile);
                if (config.TryGetValue("version", out var versionObj) &&
                    versionObj is string version &&
                    version != "1.0.0")
                {
                    codegenLogger.Error($"Unsupported variant configuration version {version} in file {configFile}.");
                    return;
                }

                var fileParameters = new Dictionary<string, object>();
                if (config.TryGetValue("config", out var fileParamsObj) &&
                    fileParamsObj is Dictionary<string, object> fileParams)
                {
                    foreach (var (key, value) in fileParams)
                        fileParameters[key] = value;
                }

                if (!config.TryGetValue("variants", out var variantsObj) ||
                    variantsObj is not Dictionary<string, object> variants)
                {

                    if (string.IsNullOrEmpty(Path.GetExtension(rootVariantName)))
                        rootVariantName = Path.ChangeExtension(rootVariantName, ".cs");
                    await CompileVariant(template, rootVariantName, fileParameters, [rootVariantName]);
                    return;
                }

                foreach (var (variantName, variantParameters) in variants)
                {
                    var parameters = variantParameters as Dictionary<string, object> ??
                                     new Dictionary<string, object>();
                    foreach (var (key, value) in fileParameters)
                        parameters[key] = value;
                    await CompileVariant(template, variantName, parameters, variants.Keys);
                }
            }
            else
                await CompileVariant(template, rootVariantName, new Dictionary<string, object>(), [rootVariantName]);
        }
        catch (Exception e)
        {
            codegenLogger.Error($"Error generating code for file {filepath}: {e}");
        }
    }

    private async Task CompileVariant(Template template, string variantName, Dictionary<string, object> fileParameters, IEnumerable<string> variants)
    {
        fileParameters["variant_name"] = Path.GetFileNameWithoutExtension(variantName);
        fileParameters["variants"] = variants;
        codegenLogger.Info($"Compiling variant {variantName}...");
        var path = Path.GetDirectoryName(filepath);
        var file = Path.Combine(path ?? string.Empty, variantName);
        if (string.IsNullOrEmpty(Path.GetExtension(file)))
            file = Path.ChangeExtension(file, ".cs");
        var code = await template.RenderAsync(new
        {
            Module = moduleParameters,
            Path = pathParameters,
            File = fileParameters
        });
        await File.WriteAllTextAsync(file, code);
        codegenLogger.Info($"Variant {variantName} compiled successfully to {file}.");
    }

    private static bool CustomTokens(string text, TextPosition position, out int length, out TokenType tokenType)
    {
        length = 0;
        tokenType = TokenType.Custom;
        return false;
    }
}