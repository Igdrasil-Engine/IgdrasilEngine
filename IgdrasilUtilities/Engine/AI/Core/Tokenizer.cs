namespace IgdrasilEngine.Engine.AI.Core;

public interface ITokenizer
{
    public void Build(string text, bool append = false);
    
    public void SetToken(string token, ulong id);
    
    public void AddToken(string token);
    public void AddTokens(string[] tokens);
    
    public void RemoveToken(string token);
    public void RemoveToken(ulong id);
    
    public void Load(string path, bool append = false);
    public void Save(string path);
    
    public ulong[] Tokenize(string content);
    public string Detokenize(ulong[] tokens);
}