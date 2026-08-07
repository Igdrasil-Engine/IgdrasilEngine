using IgdrasilEngine.Engine.Scripting;
using IgdrasilEngine.Engine.Scripting.Java;
using IgdrasilEngine.Engine.Scripting.JavaScript;
using IgdrasilEngine.Engine.Scripting.Lua;
using IgdrasilEngine.Engine.Scripting.Modules;
using IgdrasilEngine.Engine.AI.Text.Commands;
using IgdrasilLogging.Engine.Logging;
using Microsoft.ClearScript;
using Microsoft.ClearScript.JavaScript;
using System.IO.Compression;
using System.Reflection;
using IgdrasilPythonScript;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class ScriptEngineTests
{
    [Test]
    public void TestMoonScriptCompiler()
    {
        const string script = """
                              parse = require "moonscript.parse"
                              compile = require "moonscript.compile"
                              
                              moon_code = [[(-> print "hello world")!]]
                              
                              tree, err = parse.string moon_code
                              unless tree
                                error "Parse error: " .. err
                              
                              lua_code, err, pos = compile.tree tree
                              unless lua_code
                                error compile.format_error err, pos, moon_code
                              
                              -- our code is ready
                              print lua_code
                              """;
        var code = MoonScriptCompiler.Compile(script);
        Console.WriteLine(code);
    }
    
    [Test]
    public void LuaModuleTest()
    {
        var writer = new StringWriter();
        var logger = LoggerFactory.CreateLogger("TEST", new LoggingContext(
            Console.Out,
            writer
        ));
        var engine = new LuaEngine();
        engine.RegisterModule(new HelloWorldModule<LuaModuleInterface>());
        engine.RegisterModule(new LoggingModule<LuaModuleInterface>(logger));
        var result = (string)engine.Evaluate(
            """
            local greet = require("HelloWorld")
            local logger = require("logging")
            greet.greetFun()
            logger.info("This is an info message.")
            logger.error("This is an error message.")
            logger.debug("This is a debug message.")
            logger.warning("This is a warning message.")
            logger.fatal("This is a fatal message.")
            logger.wtf("This is a wtf message.")
            return greet.greet
            """
        )[0];
        Console.WriteLine(result);
        Assert.That(result, Is.EqualTo("[TEXT] Hello, World!"));
    }

    [Test]
    public void JavaScriptModuleTest()
    {
        var writer = new StringWriter();
        var logger = LoggerFactory.CreateLogger("TEST", new LoggingContext(
            Console.Out,
            writer
        ));
        var engine = new JavaScriptEngine("TestEngine");
        engine.RegisterModule(new HelloWorldModule<JavaScriptModuleInterface>());
        engine.RegisterModule(new LoggingModule<JavaScriptModuleInterface>(logger));
        engine.Execute(
            new DocumentInfo { Category = ModuleCategory.Standard },
            """
            import greet from "HelloWorld";
            import logger from "logging";
            greet.greetFun();
            logger.info("This is an info message.");
            logger.error("This is an error message.");
            logger.debug("This is a debug message.");
            logger.warning("This is a warning message.");
            logger.fatal("This is a fatal message.");
            logger.wtf("This is a wtf message.");
            global.result = greet.greet;
            """
        );
        if (!engine.TryGetValue<string>("result", out var result))
            Assert.Fail("result variable was not found.");
        Console.WriteLine(result);
        Assert.That(result, Is.EqualTo("[TEXT] Hello, World!"));
    }
    

    [Test]
    public void PythonModuleTest()
    {
        var writer = new StringWriter();
        var logger = LoggerFactory.CreateLogger("TEST", new LoggingContext(
            Console.Out,
            writer
        ));
        var engine = new PythonEngine();
        engine.RegisterModule(new HelloWorldModule<PythonModuleInterface>());
        engine.RegisterModule(new LoggingModule<PythonModuleInterface>(logger));
        var result = engine.Evaluate(
            """
            import HelloWorld as greet
            import logging as logger
            greet.greetFun()
            logger.info("This is an info message.")
            logger.error("This is an error message.")
            logger.debug("This is a debug message.")
            logger.warning("This is a warning message.")
            logger.fatal("This is a fatal message.")
            logger.wtf("This is a wtf message.")
            greet.greet
            """
        );
        Console.WriteLine(result);
        Assert.That(result, Is.EqualTo("[TEXT] Hello, World!"));
    }

    [Test]
    public void JavaModuleTest()
    {
        var engine = new JavaEngine("TestJavaEngine");
        engine.RegisterModule(new HelloWorldModule<JavaModuleInterface>());

        var result = (string)engine.Evaluate("HelloWorld.greet");
        engine.Execute("HelloWorld.greetFun()");

        Console.WriteLine(result);
        Assert.That(result, Is.EqualTo("[TEXT] Hello, World!"));
        Assert.That(engine.GetValue<Delegate>("HelloWorld.greetFun"), Is.Not.Null);
    }

    [Test]
    public void JavaJarModuleTest()
    {
        var engine = new JavaEngine("TestJavaEngine");
        var jarPath = CreateJarFromDotJavaTestCode();
        using var jarStream = File.OpenRead(jarPath);

        var buildResult = engine.LoadModule("TestJar", jarStream);

        Assert.That(buildResult.Types, Is.Not.Empty);
        Assert.That(buildResult.CompiledMethods, Is.Not.Empty);
        Assert.That(engine.GetValue<Assembly>("TestJar.assembly"), Is.Not.Null);
        Assert.That(
            engine.GetValue<Type>("TestJar.ru.alexander1248.inventory_reimagined.conditions.ConditionException"),
            Is.Not.Null);
        Assert.That(engine.GetValue<byte[]>("TestJar.resources.META-INF.MANIFEST.MF"), Is.Not.Null);
    }

    [Test]
    public void JavaCompilation_CompiledJavaCanUseHostModules()
    {
        var engine = new JavaEngine("TestJavaEngine");
        engine.RegisterModule(new HelloWorldModule<JavaModuleInterface>());

        var compilationResult = JavaCompilation.CompileJavaSource(
            """
            package smoke;

            public class HostScript {
                public static Object run() {
                    return igdrasil.scripting.JavaHost.get("HelloWorld.greet");
                }
            }
            """,
            "HostScript.java");

        using var jarStream = compilationResult.OpenReadStream();
        var result = engine.Evaluate(jarStream);

        Console.WriteLine(result);
        Assert.That(result, Is.EqualTo("[TEXT] Hello, World!"));
    }

    [Test]
    public void JavaEngine_EvaluateJavaSource_CanUseHostModules()
    {
        var engine = new JavaEngine("TestJavaEngine");
        engine.RegisterModule(new HelloWorldModule<JavaModuleInterface>());

        var result = engine.EvaluateJavaSource(
            """
            package smoke;

            public class SourceScript {
                public static Object run() {
                    return igdrasil.scripting.JavaHost.get("HelloWorld.greet");
                }
            }
            """,
            "SourceScript.java");

        Console.WriteLine(result);
        Assert.That(result, Is.EqualTo("[TEXT] Hello, World!"));
    }

    [Test]
    public void JavaEngine_ExecuteJavaSource_CanInvokeHostFunctions()
    {
        var originalWriter = Console.Out;
        var writer = new StringWriter();
        Console.SetOut(writer);

        try
        {
            var engine = new JavaEngine("TestJavaEngine");
            engine.RegisterModule(new HelloWorldModule<JavaModuleInterface>());

            engine.ExecuteJavaSource(
                """
                package smoke;

                public class InvokeScript {
                    public static void run() {
                        igdrasil.scripting.JavaHost.invoke("HelloWorld.greetFun");
                    }
                }
                """,
                "InvokeScript.java");

            Assert.That(writer.ToString(), Does.Contain("[FUNCTION] Hello, World!"));
        }
        finally
        {
            Console.SetOut(originalWriter);
            Console.WriteLine(writer.ToString());
        }
    }

    [Test]
    public void JavaEngine_EvaluateJavaFile_CanUseHostModules()
    {
        var engine = new JavaEngine("TestJavaEngine");
        engine.RegisterModule(new HelloWorldModule<JavaModuleInterface>());

        var sourcePath = CreateTemporaryJavaSourceFile(
            "FileScript.java",
            """
            package smoke;

            public class FileScript {
                public static Object run() {
                    return igdrasil.scripting.JavaHost.get("HelloWorld.greet");
                }
            }
            """);

        try
        {
            var result = engine.EvaluateJavaFile(sourcePath);
            Assert.That(result, Is.EqualTo("[TEXT] Hello, World!"));
        }
        finally
        {
            DeleteTemporarySourceFile(sourcePath);
        }
    }

    [Test]
    public void JavaEngine_ExecuteJavaFile_CanInvokeHostFunctions()
    {
        var originalWriter = Console.Out;
        var writer = new StringWriter();
        Console.SetOut(writer);

        var sourcePath = CreateTemporaryJavaSourceFile(
            "InvokeFileScript.java",
            """
            package smoke;

            public class InvokeFileScript {
                public static void run() {
                    igdrasil.scripting.JavaHost.invoke("HelloWorld.greetFun");
                }
            }
            """);

        try
        {
            var engine = new JavaEngine("TestJavaEngine");
            engine.RegisterModule(new HelloWorldModule<JavaModuleInterface>());

            engine.ExecuteJavaFile(sourcePath);

            Assert.That(writer.ToString(), Does.Contain("[FUNCTION] Hello, World!"));
        }
        finally
        {
            Console.SetOut(originalWriter);
            DeleteTemporarySourceFile(sourcePath);
        }
    }

    [Test]
    public void JavaSourceEngine_EvaluateSnippet_CanUseExecuteCommand()
    {
        var engine = new JavaSourceEngine("TestJavaSourceEngine");
        engine.RegisterModule(new HelloWorldModule<JavaModuleInterface>());

        var command = new ExecuteCommand<object, JavaModuleInterface>(
            engine,
            result => result?.ToString() ?? string.Empty);

        var output = command.Apply("""igdrasil.scripting.JavaHost.get("HelloWorld.greet")""");

        Assert.That(output, Is.EqualTo("[TEXT] Hello, World!"));
        Assert.That(command.Data, Is.EqualTo("[TEXT] Hello, World!"));
    }

    [Test]
    public void JavaSourceEngine_ExecuteSnippet_CanInvokeHostFunctions()
    {
        var originalWriter = Console.Out;
        var writer = new StringWriter();
        Console.SetOut(writer);

        try
        {
            var engine = new JavaSourceEngine("TestJavaSourceEngine");
            engine.RegisterModule(new HelloWorldModule<JavaModuleInterface>());

            engine.Execute("""igdrasil.scripting.JavaHost.invoke("HelloWorld.greetFun")""");

            Assert.That(writer.ToString(), Does.Contain("[FUNCTION] Hello, World!"));
        }
        finally
        {
            Console.SetOut(originalWriter);
        }
    }

    private class HelloWorldModule<T> : Module<T> where T : IModuleInterface
    {
        public override string Name => "HelloWorld";
        public override void Initialize(T moduleInterface)
        {
            moduleInterface.RegisterValue("greet", "[TEXT] Hello, World!");
            moduleInterface.RegisterFunction("greetFun", () => Console.WriteLine("[FUNCTION] Hello, World!"));
        }
    }

    private static string CreateJarFromDotJavaTestCode()
    {
        var javaCodeRoot = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "JavaCode"));
        Assert.That(Directory.Exists(javaCodeRoot), Is.True, $"JavaCode directory was not found at '{javaCodeRoot}'.");

        var jarPath = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"igdrasil-java-{Guid.NewGuid():N}.jar");
        ZipFile.CreateFromDirectory(javaCodeRoot, jarPath);
        return jarPath;
    }

    private static string CreateTemporaryJavaSourceFile(string fileName, string sourceCode)
    {
        var directory = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"igdrasil-java-source-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        var sourcePath = Path.Combine(directory, fileName);
        File.WriteAllText(sourcePath, sourceCode);
        return sourcePath;
    }

    private static void DeleteTemporarySourceFile(string sourcePath)
    {
        var directory = Path.GetDirectoryName(sourcePath);
        if (!string.IsNullOrWhiteSpace(directory) && Directory.Exists(directory))
        {
            Directory.Delete(directory, recursive: true);
        }
    }
}
