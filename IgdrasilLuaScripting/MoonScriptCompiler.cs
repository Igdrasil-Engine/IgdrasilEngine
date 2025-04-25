using System.Reflection;
using KeraLua;

namespace IgdrasilEngine.Engine.Scripting.Lua;

public static class MoonScriptCompiler
{
    private static readonly ResourceRequire Require;
    private static readonly NLua.Lua Lua;

    static MoonScriptCompiler()
    {
        Lua = new NLua.Lua();
        Require = new ResourceRequire("IgdrasilEngine.Engine.Scripting.Lua.lua.?.lua");
        Require.Register(Lua);
    }

    public static string Compile(string script)
    {
        Lua["moon_code"] = script;
        return (string)Lua.DoString(
            Require.LoadEmbeddedResource("compiler"),
            "compiler"
        )[0];
    }
}