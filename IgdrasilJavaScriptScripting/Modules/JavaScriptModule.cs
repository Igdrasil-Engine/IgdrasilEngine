using Microsoft.ClearScript;

namespace IgdrasilEngine.Engine.Scripting.JS.Modules;

public class JavaScriptModule(string code, Func<DocumentInfo, Dictionary<string, object>> data) : IModule
{
    internal string Code { get; } = code;
    internal Func<DocumentInfo, Dictionary<string, object>> Data { get; } = data;
}