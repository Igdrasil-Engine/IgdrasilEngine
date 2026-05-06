namespace IgdrasilEngine.Engine.AI.Text.Commands;

/// <summary>
/// Исполнитель команд в потоке токенов.
/// </summary>
public interface ICommandExecutor
{
    string CommandFormat { get; }
    string Process(string delta, ref string executorData, IReadOnlyDictionary<string, ICommand> commands);
    Task<string> ProcessAsync(string delta, string executorData, IReadOnlyDictionary<string, ICommand> commands,
        CancellationToken cancellationToken = default);
}