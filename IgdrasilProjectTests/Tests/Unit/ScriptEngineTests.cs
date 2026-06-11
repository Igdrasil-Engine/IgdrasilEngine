using IgdrasilEngine.Engine.Scripting;
using IgdrasilEngine.Engine.Scripting.JS;
using IgdrasilEngine.Engine.Scripting.Lua;
using IgdrasilEngine.Engine.Scripting.Modules;
using IgdrasilLogging.Engine.Logging;
using Microsoft.ClearScript;
using Microsoft.ClearScript.JavaScript;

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
        var result = (string)engine.Evaluate(
            new DocumentInfo { Category = ModuleCategory.Standard },
            """
            import greet from "HelloWorld"
            import logger from "logging"
            greet.greetFun()
            logger.info("This is an info message.")
            logger.error("This is an error message.")
            logger.debug("This is a debug message.")
            logger.warning("This is a warning message.")
            logger.fatal("This is a fatal message.")
            logger.wtf("This is a wtf message.")
            return greet.greet
            """
        );
        Console.WriteLine(result);
        Assert.That(result, Is.EqualTo("[TEXT] Hello, World!"));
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
}