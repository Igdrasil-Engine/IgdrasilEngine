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
    
    public string Verifier() => IgdrasilEngine.Engine.Utils.HashHelper.GenerateSha256(JsonUtils.Serialize(this));

    [JsonIgnore]
    public DateTime ActivationDate
    {
        get => DateTime.UnixEpoch.AddMilliseconds(StartTime); 
        private set => StartTime = (long) value.Subtract(DateTime.UnixEpoch).TotalMilliseconds;
    }
    [JsonIgnore]
    public DateTime ExpirationDate => DateTime.UnixEpoch.AddMilliseconds(StartTime).AddDays(ExpiresAfter);
}