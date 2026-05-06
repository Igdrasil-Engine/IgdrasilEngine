namespace IgdrasilEngine.Engine.AI.Text.Commands;

/// <summary>
/// Базовый интерфейс команды агента.
/// </summary>
public interface ICommand
{
    IReadOnlyList<string> Aliases { get; }
    string Description { get; }
    string Help { get; }
    string? Data { get; }

    void Reset();
    string Apply(string args);
    Task<string> ApplyAsync(string args, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Apply(args));
    }
}