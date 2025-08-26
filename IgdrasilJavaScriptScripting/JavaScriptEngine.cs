using System.Diagnostics.CodeAnalysis;
using Microsoft.ClearScript;
using Microsoft.ClearScript.JavaScript;
using Microsoft.ClearScript.V8;

namespace IgdrasilEngine.Engine.Scripting.JS;

public class JavaScriptEngine : IScriptEngine<object, JavaScriptModuleInterface>
{
    private readonly V8ScriptEngine _engine;
    public bool IsDebug { get; }

    public JavaScriptEngine(string name)
    {
        _engine = new V8ScriptEngine(nameof(name), V8ScriptEngineFlags.EnableTaskPromiseConversion);
        LoadDefaultSettings();
    }
    public JavaScriptEngine(string name, V8RuntimeConstraints constraints)
    {
        _engine = new V8ScriptEngine(name, constraints, V8ScriptEngineFlags.EnableTaskPromiseConversion);
        LoadDefaultSettings();
    }
    public JavaScriptEngine(string name, V8RuntimeConstraints constraints, V8ScriptEngineFlags flags)
    {
        if ((flags & V8ScriptEngineFlags.EnableDebugging) == V8ScriptEngineFlags.EnableDebugging) IsDebug = true;
        _engine = new V8ScriptEngine(name, constraints, flags | V8ScriptEngineFlags.EnableTaskPromiseConversion);
        LoadDefaultSettings();
    }
    public JavaScriptEngine(string name, V8RuntimeConstraints constraints, V8ScriptEngineFlags flags, int debugPort)
    {
        if ((flags & V8ScriptEngineFlags.EnableDebugging) == V8ScriptEngineFlags.EnableDebugging) IsDebug = true;
        _engine = new V8ScriptEngine(name, constraints, flags | V8ScriptEngineFlags.EnableTaskPromiseConversion, debugPort);
        LoadDefaultSettings();
    }
    public JavaScriptEngine(string name, V8ScriptEngineFlags flags)
    {
        if ((flags & V8ScriptEngineFlags.EnableDebugging) == V8ScriptEngineFlags.EnableDebugging) IsDebug = true;
        _engine = new V8ScriptEngine(name, flags | V8ScriptEngineFlags.EnableTaskPromiseConversion);
        LoadDefaultSettings();
    }
    public JavaScriptEngine(string name, V8ScriptEngineFlags flags, int debugPort)
    {
        if ((flags & V8ScriptEngineFlags.EnableDebugging) == V8ScriptEngineFlags.EnableDebugging) IsDebug = true;
        _engine = new V8ScriptEngine(name, flags | V8ScriptEngineFlags.EnableTaskPromiseConversion, debugPort);
        LoadDefaultSettings();
    }
    public DocumentSettings DocumentSettings => _engine.DocumentSettings;
    public string StackTrace => _engine.GetStackTrace();
    private void LoadDefaultSettings()
    {
        Global.global = Global;
        DocumentSettings.AccessFlags = DocumentAccessFlags.EnableAllLoading;
        DocumentSettings.SearchPath = $";{Directory.GetCurrentDirectory()}";
        // _engine.AddHostObject("console", new Console(this));
        // Path.Initialize(_engine);
        // Encoding.Initialize(_engine);
        // Encryption.Initialize(_engine);
        // Compression.Initialize(_engine);
        // Filesystem.Initialize(_engine);
        // FilesystemAsync.Initialize(_engine);
    }
    public dynamic Global => _engine.Global;

    public object Evaluate(string script) => _engine.Evaluate(script);
    public object Evaluate(DocumentInfo info, string script) => _engine.Evaluate(info, script);
    public void Execute(string script) => _engine.Execute(script);
    public void Execute(DocumentInfo info, string script) => _engine.Execute(info, script);

    public void RegisterModule(Module<JavaScriptModuleInterface> module)
    {
        var moduleInterface = new JavaScriptModuleInterface(
            type => type.ToHostType(_engine)
        );
        module.Initialize(moduleInterface);
        _engine.DocumentSettings.AddSystemDocument(
            module.Name,
            ModuleCategory.Standard,
            moduleInterface.Generator,
            moduleInterface.Context
        );
    }


    public void SetValue<T>(string name, T value) => _engine.Global[name] = value;

    public void DeleteValue<T>(string name) => _engine.Global[name] = null;

    public T? GetValue<T>(string name) => _engine.Global[name] is T value ? value : default;

    public bool TryGetValue<T>(string name, [NotNullWhen(true)] out T? value)
    {
        if (_engine.Global[name] is T val)
        {
            value = val;
            return true;
        }
        value = default;
        return false;
    }

    public IScript<object> Compile(string script) => new JavaScriptExecutable(_engine, script);
    public IScript<object> Compile(DocumentInfo info, string script) =>  new JavaScriptExecutable(_engine, info, script);

    public void Dispose() => _engine.Dispose();
}