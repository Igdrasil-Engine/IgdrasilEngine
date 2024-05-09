namespace IgdrasilEngine.Engine.IO;

public interface IFileFormat<T>
{
    void Save(string file, T data);
    T Load(string file);
}