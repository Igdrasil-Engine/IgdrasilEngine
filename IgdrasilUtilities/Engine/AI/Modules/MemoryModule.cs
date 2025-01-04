using System.Text.RegularExpressions;

namespace IgdrasilUtilities.Engine.AI.Modules;

public partial class MemoryModule : IModule
{
    private string Format;
    public string Keyword => "memorize";
    public string ArgumentDescription => "text with index";
    public string Description { get; private set; }

    private readonly string[] memories;

    public MemoryModule(int memoryCount)
    {
        Format = $"Memories are a small storage for {memoryCount} important records, numbered from 0 to {memoryCount - 1}. " +
            "You can record or overwrite a memory in a cell by specifying the record number and the record itself separated by a period with a space in the argument. " +
            $"Example: [{Keyword} 1. My memory.].\n" +
            "Current memories:\n{0}";
        memories = new string[memoryCount];
        Array.Fill(memories, string.Empty);
        SetDescription();
    }

    public string Execute(string args)
    {
        var match = Regex().Match(args);
        if (!match.Success) return $"Wrong argument! Right format: [{Keyword} 1. My memory.].";
        
        var index = int.Parse(match.Groups["number"].Value);
        if (index < 0 || index >= memories.Length) 
            return $"Out of bounds! Memories numbered from 0 to {memories.Length - 1}.";
        
        memories[index] = match.Groups["text"].Value;
        SetDescription();
        return "Memory saved!";
    }

    private void SetDescription() => Description = string.Format(Format, string.Join("\n", memories.Select((s, i) => $"{i}. {s}")));
    
    [GeneratedRegex(@"(?'number'\d+). (?'text'.+)")]
    private static partial Regex Regex();
}