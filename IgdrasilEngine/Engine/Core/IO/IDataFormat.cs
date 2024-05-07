namespace IgdrasilEngine.Engine.Core.IO;

public interface IDataFormat<T>
{
    string Pack(T data);
    T Unpack(string str);
}