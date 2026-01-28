using CommandLine;
using GuidingTurtle;
using GuidingTurtle.Configuration;
using GuidingTurtle.Services;
using IgdrasilLogging.Engine.Logging;

// Создаем логгер
using var logWriter = new StreamWriter("guidingturtle.log");
var loggingContext = new LoggingContext(Console.Out, logWriter);

var result = await Parser.Default.ParseArguments<Options>(args)
    .WithParsedAsync(async options =>
    {
        // Настраиваем уровень логгирования
        loggingContext.Level = options.Verbose ? LoggingLevel.All : LoggingLevel.Default;

        var logger = LoggerFactory.CreateLogger("GuidingTurtle", loggingContext);
        Thread.CurrentThread.Name = "DocGen";

        try
        {
            // Загружаем конфигурацию
            logger.Info("Loading configuration from: " + options.ConfigPath);
            var configPath = Path.GetFullPath(options.ConfigPath);
            
            if (!File.Exists(configPath))
            {
                logger.Error($"Configuration file not found: {configPath}");
                return;
            }

            var config = DocsGenConfig.LoadFromFile(configPath);
            if (!string.IsNullOrEmpty(config.Navigation.BaseUrl) && !config.Navigation.BaseUrl.StartsWith('/'))
                config.Navigation.BaseUrl = "/" + config.Navigation.BaseUrl;
            
            logger.Info($"✓ Configuration loaded: {config.Project.Name} v{config.Project.Version}");

            // Определяем базовый путь (папка конфигурации)
            var configDir = Path.GetDirectoryName(configPath) ?? ".";

            // Разрешаем TemplatePath: сначала относительно конфига, иначе рядом с исполняемым файлом
            var templatePath = config.Generator.TemplatePath;
            if (!Path.IsPathRooted(templatePath))
            {
                var configTemplates = Path.Combine(configDir, templatePath);
                if (Directory.Exists(configTemplates))
                {
                    templatePath = configTemplates;
                }
                else
                {
                    var exeTemplates = Path.Combine(AppContext.BaseDirectory, templatePath);
                    if (Directory.Exists(exeTemplates))
                    {
                        templatePath = exeTemplates;
                    }
                    else
                    {
                        var exeDefaultTemplates = Path.Combine(AppContext.BaseDirectory, "Templates");
                        if (Directory.Exists(exeDefaultTemplates))
                            templatePath = exeDefaultTemplates;
                        else
                            templatePath = configTemplates; // последний шанс — путь рядом с конфигом
                    }
                }
            }
            else if (!Directory.Exists(templatePath))
            {
                var exeDefaultTemplates = Path.Combine(AppContext.BaseDirectory, "Templates");
                if (Directory.Exists(exeDefaultTemplates))
                    templatePath = exeDefaultTemplates;
            }
            config.Generator.TemplatePath = Path.GetFullPath(templatePath);

            // Определяем выходную директорию
            var outputPath = options.OutputDirectory ?? config.Output.OutputPath;
            if (!Path.IsPathRooted(outputPath))
            {
                // Разрешаем относительный путь относительно файла конфигурации, а не исполняемого файла
                outputPath = Path.Combine(configDir, outputPath);
            }
            outputPath = Path.GetFullPath(outputPath);

            // Очищаем директорию если нужно
            if (options.Clean && Directory.Exists(outputPath))
            {
                logger.Info($"Cleaning output directory: {outputPath}");
                Directory.Delete(outputPath, true);
            }

            Directory.CreateDirectory(outputPath);

            // Создаем и запускаем пайплайн
            logger.Info("");
            var pipeline = new DocumentationPipeline(
                logger,
                config.Api,
                config.Project,
                config.Generator,
                config.Linker,
                config.Navigation,
                configDir
            );

            var success = await pipeline.GenerateDocumentationAsync(outputPath);

            if (!success)
            {
                logger.Error("Documentation generation failed");
                return;
            }

            logger.Info("");
            logger.Info($"Output directory: {outputPath}");

            // Запускаем сервер если требуется
            if (options.Serve)
            {
                logger.Info("");
                logger.Info("▶ Starting Static Server");
                logger.Info(new string('─', 64));

                try
                {
                    var server = new StaticServer(outputPath, config.Navigation.BaseUrl, options.Port);
                    var serverTask = server.StartAsync(message =>
                    {
                        logger.Info(message);
                    });

                    logger.Info($"Server is running. Press Ctrl+C to stop.");
                    logger.Info("");

                    // Ожидаем завершения сервера (до Ctrl+C)
                    await serverTask;
                }
                catch (Exception ex)
                {
                    logger.Error($"Server error: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error($"Fatal error: {ex.Message}");
            if (options.Verbose)
                logger.Error(ex.StackTrace ?? "");
        }
    });

namespace GuidingTurtle
{
    /// <summary>
    /// Параметры командной строки для GuidingTurtle
    /// </summary>
    class Options
    {
        /// <summary>
        /// Путь к .sln файлу, для которого генерируется документация.
        /// </summary>
        [Value(0, Required = true, MetaName = "config", HelpText = "Path to the .sln file")]
        public string ConfigPath { get; set; } = string.Empty;

        /// <summary>
        /// Включить подробный вывод логов и стек-трейсы.
        /// </summary>
        [Option('v', "verbose", Required = false, HelpText = "Enable verbose output with stack traces")]
        public bool Verbose { get; set; }

        /// <summary>
        /// Папка для вывода сгенерированной документации.
        /// </summary>
        [Option('o', "output", Required = false, HelpText = "Override output directory")]
        public string? OutputDirectory { get; set; }

        /// <summary>
        /// Очистить выходную директорию перед генерацией.
        /// </summary>
        [Option('c', "clean", Required = false, HelpText = "Clean output directory before generation", Default = false)]
        public bool Clean { get; set; }

        /// <summary>
        /// Запустить встроенный статический сервер после генерации.
        /// </summary>
        [Option('s', "serve", Required = false, HelpText = "Start static server after generation", Default = false)]
        public bool Serve { get; set; }

        /// <summary>
        /// Порт статического сервера (по умолчанию 8000).
        /// </summary>
        [Option('p', "port", Required = false, HelpText = "Port for static server", Default = 8000)]
        public int Port { get; set; }
    }
}