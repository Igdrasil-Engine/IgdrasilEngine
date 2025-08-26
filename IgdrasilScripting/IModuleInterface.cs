namespace IgdrasilEngine.Engine.Scripting;

public interface IModuleInterface
{
    public bool AddExternalFunction(string path, Delegate function);
    public bool AddExternalValue<T>(string path, T value);
    public bool AddExternalClass(string path, Type @class);
    
    public bool Remove(string path);
    public bool Has(string path);
}