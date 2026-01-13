using CommandLine;
using IgdrasilLogging.Engine.Logging;
using SapphireCodegen.Codegen;

namespace SapphireCodegen;

public static class Program
{
    public class Options
    {
        [Option('v', "verbose", Required = false, HelpText = "Set output to verbose messages.")]
        public bool Verbose { get; set; }
        
        [Option('i', "input", Required = true, HelpText = "Input folder for code generation.")]
        public string InputFolder { get; set; } = string.Empty;
    }

    public static void Main(string[] args)
    {
        Parser.Default.ParseArguments<Options>(args).WithParsed(RunCodegen);
    }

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