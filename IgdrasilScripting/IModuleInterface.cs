namespace IgdrasilEngine.Engine.Scripting;

public interface IModuleInterface
{
    public bool RegisterFunction(string path, Delegate function);
    public bool RegisterValue<T>(string path, T value);
    public bool RegisterClass(string path, Type @class);
    
    public bool Unregister(string path);
    public bool Has(string path);
}