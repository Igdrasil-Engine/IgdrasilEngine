namespace IgdrasilEngine.Engine.Core.IO;

public interface IFileFormat<T>
{
    void Save(string file, T data);
    T Load(string file);
}