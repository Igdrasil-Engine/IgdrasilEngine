using IgdrasilLogging.Engine.Logging;
using SapphireCodegen.Utils;
using Scriban;
using Scriban.Functions;
using Scriban.Parsing;
using Scriban.Runtime;

namespace SapphireCodegen.Codegen;

/// <summary>
/// Генератор кода для одного файла шаблона
/// Обрабатывает .scriban или .sbn файлы и генерирует код на основе параметров и вариантов
/// </summary>
/// <param name="filepath">Полный путь к файлу шаблона</param>
/// <param name="moduleParameters">Параметры уровня модуля (из .csproj)</param>
/// <param name="pathParameters">Параметры уровня пути (из params.yml)</param>
/// <param name="codegenLogger">Логгер для событий генерации кода</param>
/// <param name="ioLogger">Логгер для операций ввода-вывода</param>
public class CodegenFile(
    string filepath, 
    Dictionary<string, object> moduleParameters, 
    Dictionary<string, object> pathParameters,
    ILogger codegenLogger,
    ILogger ioLogger
) : ICodegen
{
    /// <summary>
    /// Параметры парсера Scriban с поддержкой Liquid синтаксиса
    /// </summary>
    private static readonly ParserOptions ParserOptions = new()
    {
        LiquidFunctionsToScriban = true
    };

    /// <summary>
    /// Параметры лексера Scriban для обработки синтаксиса шаблонов
    /// </summary>
    private static readonly LexerOptions LexerOptions = new()
    {
        Lang = ScriptLang.Default,
        EnableIncludeImplicitString = true,
        // TryMatchCustomToken = CustomTokens,
    };
    
    /// <summary>
    /// Генерирует код из файла шаблона, обрабатывая варианты если они определены
    /// </summary>
    /// <returns>Task представляющий асинхронную операцию генерации</returns>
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

                var fileParameters = new Dictionary<string, object>(pathParameters);
                if (config.TryGetValue("config", out var fileParamsObj) &&
                    fileParamsObj is Dictionary<string, object> fileParams)
                    Merger.MergeDictionary(fileParams, fileParameters);
                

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
                    Merger.MergeDictionary(fileParameters, parameters);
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

    /// <summary>
    /// Компилирует один вариант шаблона с указанными параметрами
    /// Выполняет многопроходную компиляцию пока результат не стабилизируется
    /// </summary>
    /// <param name="template">Скомпилированный Scriban шаблон</param>
    /// <param name="variantName">Имя варианта (используется для имени выходного файла)</param>
    /// <param name="fileParameters">Параметры для этого варианта</param>
    /// <param name="variants">Список всех доступных вариантов</param>
    /// <returns>Task представляющий асинхронную операцию компиляции</returns>
    private async Task CompileVariant(Template template, string variantName, Dictionary<string, object> fileParameters, IEnumerable<string> variants)
    {
        fileParameters["variant_name"] = Path.GetFileNameWithoutExtension(variantName);
        fileParameters["variants"] = variants;
        var path = Path.GetDirectoryName(filepath) ?? string.Empty;
        fileParameters["path"] = path;
        fileParameters["filepath"] = Path.Combine(path, variantName + ".cs");
        codegenLogger.Info($"Compiling variant {variantName}...");
        
        var dictionary = new Dictionary<string, object>();
        Merger.MergeDictionary(moduleParameters, dictionary);
        Merger.MergeDictionary(fileParameters, dictionary);
        
        TemplateContext ctx = new();
        ctx.PushGlobal(ScriptObject.From(dictionary));
        
        var result = await template.RenderAsync(dictionary);
        string old;
        var pass = 0;

        try
        {
            do
            {
                pass++;
                old = result;
                template = Template.Parse(result, filepath, ParserOptions, LexerOptions);
                if (template.HasErrors)
                {
                    await File.WriteAllTextAsync(Path.Combine(path, variantName + ".sbn.fail"), result);
                    codegenLogger.Error($"Failed to generate pass {pass} for variant {variantName} of file: {filepath}");
                    codegenLogger.Error($"Template parsing errors:\n{string.Join("\n", template.Messages)}");
                    return;
                }

                result = await template.RenderAsync(dictionary);
            } while (old != result);
        }
        catch (Exception e)
        {
            await File.WriteAllTextAsync(Path.Combine(path, variantName + ".sbn.fail"), result);
            throw new Exception($"Failed to generate pass {pass} for variant {variantName} of file: {filepath}", e);
        }

        // File path generation
        var file = "{{filepath}}";
        try
        {
            template = Template.Parse(file, null, ParserOptions, LexerOptions);
            file = await template.RenderAsync(dictionary);
            do
            {
                old = file;
                template = Template.Parse(file, null, ParserOptions, LexerOptions);
                if (template.HasErrors)
                {
                    codegenLogger.Error($"Failed to generate filename for variant {variantName} of file: {filepath}");
                    codegenLogger.Error($"Template parsing errors:\n{string.Join("\n", template.Messages)}");
                    return;
                }

                file = await template.RenderAsync(dictionary);
            } while (old != file);
        }
        catch (Exception e)
        {
            throw new Exception($"Failed to generate filename for variant {variantName} of file: {filepath}", e);
        }

        await File.WriteAllTextAsync(file, result);
        codegenLogger.Info($"Variant {variantName} compiled successfully to {file} after {pass} passes.");
    }
}