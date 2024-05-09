namespace IgdrasilEngine.Engine.IO;

public interface IDataFormat<T>
{
    string Pack(T data);
    T Unpack(string str);
}