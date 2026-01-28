namespace IgdrasilEngine.Engine.Scripting.Lua;

/// <summary>
/// Compiles MoonScript code into Lua code.
/// </summary>
public static class MoonScriptCompiler
{
    /// <summary>
    /// Resource require for loading MoonScript compiler.
    /// </summary>
    private static readonly ResourceRequire Require;
    /// <summary>
    /// NLua Lua state used for compilation.
    /// </summary>
    private static readonly NLua.Lua Lua;
    /// <summary>
    /// Static constructor to initialize the Lua state and register the resource require.
    /// </summary>
    static MoonScriptCompiler()
    {
        Lua = new NLua.Lua();
        Require = new ResourceRequire("IgdrasilEngine.Engine.Scripting.Lua.lua.?.lua");
        Require.Register(Lua);
    }
    /// <summary>
    /// Compiles MoonScript code into Lua code.
    /// </summary>
    /// <param name="script">MoonScript code to compile.</param>
    /// <returns>Compiled Lua code.</returns>
    public static string Compile(string script)
    {
        Lua["moon_code"] = script;
        return (string)Lua.DoString(
            Require.LoadEmbeddedResource("compiler"),
            "compiler"
        )[0];
    }
}