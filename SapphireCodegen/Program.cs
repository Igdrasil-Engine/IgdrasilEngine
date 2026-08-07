using CommandLine;
using IgdrasilLogging.Engine.Logging;
using SapphireCodegen.Codegen;

namespace SapphireCodegen
{
    /// <summary>
    /// Главная точка входа для SapphireCodegen - генератора кода на основе Scriban шаблонов
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// Параметры командной строки для управления процессом генерации кода
        /// </summary>
        public class Options
        {
            /// <summary>
            /// Включить подробное логирование (уровень DEBUG)
            /// </summary>
            [Option('v', "verbose", Required = false, HelpText = "Set output to verbose messages.")]
            public bool Verbose { get; set; }
        
            /// <summary>
            /// Путь к папке, содержащей шаблоны для генерации кода
            /// </summary>
            [Option('i', "input", Required = true, HelpText = "Input folder for code generation.")]
            public string InputFolder { get; set; } = string.Empty;
        }

        /// <summary>
        /// Точка входа приложения - парсит аргументы командной строки и запускает генерацию
        /// </summary>
        /// <param name="args">Аргументы командной строки</param>
        public static void Main(string[] args)
        {
            Parser.Default.ParseArguments<Options>(args).WithParsed(RunCodegen);
        }

        /// <summary>
        /// Запускает процесс генерации кода с указанными параметрами
        /// </summary>
        /// <param name="options">Параметры командной строки</param>
        private static void RunCodegen(Options options)
        {
            using var logWriter = new StreamWriter("codegen.log");
            var context = new LoggingContext(
                Console.Out,
                logWriter
            );
            if (options.Verbose) context.Level = LoggingLevel.All;
            var codegenLogger = LoggerFactory.CreateLogger("Codegen", context);
            var ioLogger = LoggerFactory.CreateLogger("IO", context);
            Thread.CurrentThread.Name = "Codegen";
            codegenLogger.Info("Starting code generation...");
            var root = new CodegenFolder(
                options.InputFolder,
                new Dictionary<string, object>(),
                new Dictionary<string, object>(),
                codegenLogger,
                ioLogger
            );
            root.GenerateCode().GetAwaiter().GetResult();
            codegenLogger.Info("Code generation completed.");
        }
    }
}