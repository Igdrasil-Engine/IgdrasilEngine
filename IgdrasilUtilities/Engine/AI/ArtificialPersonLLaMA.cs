using System.Text.RegularExpressions;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.IO.Serializables;
using LLama;
using LLama.Common;

namespace IgdrasilUtilities.Engine.AI;

public partial class ArtificialPersonLLaMA : GameObject, IBinarySerializable
{
    private readonly InferenceParams _params;
    private readonly Dictionary<string, IModule> _modules;
    private readonly ChatSession _session;
    public ArtificialPersonLLaMA(InferenceParams @params, IModule[] modules, 
        string system = "The dialogue supports some modules that are inserted into the text in the format [<name> <arguments>]. Your role Assistance.")
    {
        _params = @params;
        _modules = modules.ToDictionary(module => module.Keyword);
        var history = new ChatHistory();
        history.AddMessage(AuthorRole.System, system);
        _session = LLaMA.CreateSession(history);
    }

    public void Save(BinaryWriter writer)
    {
        writer.Write(_session.History.Messages.Count);
        foreach (var message in _session.History.Messages)
        {
            writer.Write((sbyte)message.AuthorRole);
            writer.Write(message.Content);
        }
    }
    public void Load(BinaryReader reader)
    {
        _session.History.Messages.Clear();
        var count = reader.ReadInt32();
        for (int i = 0; i < count; i++)
            _session.History.AddMessage((AuthorRole)reader.ReadSByte(), reader.ReadString());
    }
    public void AddGameMessage(string role, string message) => _session.History.AddMessage(AuthorRole.User,$"{role}: {message}");


    public async IAsyncEnumerable<string> Chat(string content)
    {
        var message = new ChatHistory.Message(AuthorRole.User, $"Modules:\n {
            string.Join("\n", _modules.Values.Select(module => $"[{module.Keyword} <{module.ArgumentDescription}>] - {module.Description}"))
        }\n{content}");
        var commandFlag = false;
        var command = "";
        var moduleResponses = new Dictionary<string, string>();
        while (true)
        {
            await foreach (var msg in _session.ChatAsync(message, _params))
            {
                if (msg.Contains('[')) commandFlag = true;
                if (commandFlag)
                {
                    command += msg;
                    if (!msg.Contains(']')) continue;
                    commandFlag = false;
                    var match = CommandRegex().Match(command);
                    if (match.Success)
                    {
                        if (_modules.TryGetValue(match.Groups["name"].Value, out var module))
                            moduleResponses[match.Value] = module.Execute(match.Groups["args"].Value);
                        else
                            moduleResponses[match.Value] = "Module not found!";
                        yield return CommandRegex().Replace(command, "");
                    }
                    else
                        yield return command;
                    
                    command = "";
                }
                else 
                    yield return msg;
            }
            if (moduleResponses.Count == 0) break;
            message = new ChatHistory.Message(AuthorRole.User,
                $"This information only for you! If you want you can reply about result! DON'T REPEAT COMMANDS IN RESPONSE!" +
                $"Modules:\n {string.Join("\n", _modules.Values.Select(module => $"[{module.Keyword} <{module.ArgumentDescription}>] - {module.Description}"))}" +
                $"\nCommand results:\n{string.Join("\n", moduleResponses.Select(pair => $"{pair.Key} - {pair.Value}"))}");
            moduleResponses.Clear();
            commandFlag = false;
            command = "";
        }
    }

    public byte[] Serialize()
    {
        using var ms = new MemoryStream();
        using var bw = new BinaryWriter(ms);
        Save(bw);
        bw.Flush();
        return ms.ToArray();
    }

    public void Deserialize(byte[] data)
    {
        using var ms = new MemoryStream(data);
        using var br = new BinaryReader(ms);
        Load(br);
    }

    [GeneratedRegex(@"\[(?'name'[\w]+) (?'args'.+?)\]")]
    private static partial Regex CommandRegex();
}