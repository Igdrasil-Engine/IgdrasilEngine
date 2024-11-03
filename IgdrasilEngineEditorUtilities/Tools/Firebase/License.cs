using IgdrasilEngine.Engine.IO;
using Newtonsoft.Json;

namespace IgdrasilEngineEditorUtilities.Tools.Firebase;

public class License
{
    public License() { }
    public License(string type, double expiresAfter)
    {
        Id = Guid.NewGuid().ToString();
        Type = type;
        ActivationDate = DateTime.UtcNow;
        ExpiresAfter = expiresAfter;
    }
        
        
    [JsonProperty(Required = Required.Always)]
    public string Id { get; private set; }

    [JsonProperty(Required = Required.Always)]
    public string Type { get; private set; }
        
    [JsonProperty(Required = Required.Always)]
    public long StartTime { get; private set; }
        
    [JsonProperty(Required = Required.Always)]
    public double ExpiresAfter { get; private set; }
    
    public string Verifier() => IgdrasilEngine.Engine.Utils.Hash.GenerateSha256(JsonUtils.Serialize(this));

    [JsonIgnore]
    public DateTime ActivationDate
    {
        get => DateTime.FromBinary(StartTime); 
        private set => StartTime = value.ToBinary();
    }
    [JsonIgnore]
    public DateTime ExpirationDate => DateTime.FromBinary(StartTime).AddDays(ExpiresAfter);
}