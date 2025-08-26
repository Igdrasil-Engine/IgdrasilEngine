namespace IgdrasilEngine.Engine.AI.Core;

public class TrieTokenizer : ITokenizer
{
    public void Build(string text, bool append = false)
    {
        throw new NotImplementedException();
    }

    public void SetToken(string token, ulong id)
    {
        throw new NotImplementedException();
    }

    public void AddToken(string token)
    {
        throw new NotImplementedException();
    }

    public void AddTokens(string[] tokens)
    {
        throw new NotImplementedException();
    }

    public void RemoveToken(string token)
    {
        throw new NotImplementedException();
    }

    public void RemoveToken(ulong id)
    {
        throw new NotImplementedException();
    }

    public void Load(string path, bool append = false)
    {
        throw new NotImplementedException();
    }

    public void Save(string path)
    {
        throw new NotImplementedException();
    }

    public ulong[] Tokenize(string content)
    {
        throw new NotImplementedException();
    }

    public string Detokenize(ulong[] tokens)
    {
        throw new NotImplementedException();
    }
}