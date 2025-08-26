using IgdrasilEngine.Engine.Scripting;
using IgdrasilEngine.Engine.Scripting.JS;
using IgdrasilEngine.Engine.Scripting.Lua;
using Microsoft.ClearScript;
using Microsoft.ClearScript.JavaScript;

namespace EngineUnitTests;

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
        var engine = new LuaEngine();
        engine.RegisterModule(new HelloWorldModule<LuaModuleInterface>());
        var result = (string)engine.Evaluate("""
                                             local greet = require("HelloWorld")
                                             greet.greetFun()
                                             return greet.greet
                                             """)[0];
        Console.WriteLine(result);
        Assert.That(result, Is.EqualTo("[TEXT] Hello, World!"));
    }

    [Test]
    public void JavaScriptModuleTest()
    {
        var engine = new JavaScriptEngine("TestEngine");
        engine.RegisterModule(new HelloWorldModule<JavaScriptModuleInterface>());
        var result = (string)engine.Evaluate(
            new DocumentInfo{ Category = ModuleCategory.Standard },
            """
            import greet from "HelloWorld"
            greet.greetFun()
            greet.greet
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
            moduleInterface.AddExternalValue("greet", "[TEXT] Hello, World!");
            moduleInterface.AddExternalFunction("greetFun", () => Console.WriteLine("[FUNCTION] Hello, World!"));
        }
    }
}