using System.Diagnostics;
using System.Text;

namespace IgdrasilEngine.Engine.AI.Text.Commands.CommandExecutors;

public class SimpleCommandExecutor(
    string commandOpen = "{", string commandClose = "}",
    int maxNestedDepth = 5
) : ICommandExecutor
{
    private bool _inCommand;
    private readonly StringBuilder _command = new();

    public event Action<string, string, string, TimeSpan>? OnCommandExecuted;

    public string CommandFormat => $"{commandOpen}(name) (subcommand) (args){commandClose}, где name - имя команды, subcommand - подкоманды, если они есть, args - аргументы команды";

    public string Process(string delta, ref string executorData, IReadOnlyDictionary<string, ICommand> commands)
    {
        if (!_inCommand)
        {
            var commandOpenIndex = delta.IndexOf(commandOpen, StringComparison.InvariantCulture);
            if (commandOpenIndex == -1) return delta;
            _inCommand = true;
            _command.Append(delta.AsSpan(commandOpenIndex + commandOpen.Length));
            return delta[..commandOpenIndex];
        }

        var commandCloseIndex = delta.IndexOf(commandClose, StringComparison.InvariantCulture);
        if (commandCloseIndex == -1)
        {
            _command.Append(delta);
            return string.Empty;
        }

        _command.Append(delta.AsSpan(0, commandCloseIndex));
        var result = delta[(commandCloseIndex + commandClose.Length)..];
        var commandFull = _command.ToString();
        _command.Clear();
        _inCommand = false;

        return ExecuteCommand(commandFull, ref executorData, commands) + result;
    }

    public async Task<string> ProcessAsync(string delta, string executorData, IReadOnlyDictionary<string, ICommand> commands,
        CancellationToken cancellationToken = default)
    {
        if (!_inCommand)
        {
            var commandOpenIndex = delta.IndexOf(commandOpen, StringComparison.InvariantCulture);
            if (commandOpenIndex == -1) return delta;
            _inCommand = true;
            _command.Append(delta.AsSpan(commandOpenIndex + commandOpen.Length));
            return delta[..commandOpenIndex];
        }

        var commandCloseIndex = delta.IndexOf(commandClose, StringComparison.InvariantCulture);
        if (commandCloseIndex == -1)
        {
            _command.Append(delta);
            return string.Empty;
        }

        _command.Append(delta.AsSpan(0, commandCloseIndex));
        var result = delta[(commandCloseIndex + commandClose.Length)..];
        var commandFull = _command.ToString();
        _command.Clear();
        _inCommand = false;

        var execResult = await ExecuteCommandAsync(commandFull, executorData, commands, cancellationToken);
        return execResult + result;
    }

    private string ExecuteCommand(string commandFull, ref string executorData,
        IReadOnlyDictionary<string, ICommand> commands, int depth = 0)
    {
        if (depth >= maxNestedDepth)
            return commandOpen + commandFull + commandClose;

        var nestedOpenIndex = commandFull.IndexOf(commandOpen, StringComparison.InvariantCulture);
        if (nestedOpenIndex >= 0)
        {
            var nestedCloseIndex = commandFull.IndexOf(commandClose, nestedOpenIndex, StringComparison.InvariantCulture);
            if (nestedCloseIndex > nestedOpenIndex)
            {
                var before = commandFull[..nestedOpenIndex];
                var nested = commandFull[(nestedOpenIndex + commandOpen.Length)..nestedCloseIndex];
                var after = commandFull[(nestedCloseIndex + commandClose.Length)..];

                var nestedResult = ExecuteCommand(nested, ref executorData, commands, depth + 1);
                commandFull = before + nestedResult + after;
            }
        }

        var spaceIndex = commandFull.IndexOf(' ');
        string command, args;
        if (spaceIndex == -1)
        {
            command = commandFull.Trim();
            args = string.Empty;
        }
        else
        {
            command = commandFull[..spaceIndex].Trim();
            args = commandFull[(spaceIndex + 1)..].Trim();
        }

        if (!commands.TryGetValue(command, out var cmd))
            return commandOpen + commandFull + commandClose;

        var sw = Stopwatch.StartNew();
        string result;

        try
        {
            if (args.Equals("help", StringComparison.InvariantCultureIgnoreCase))
            {
                AppendExecutorData(ref executorData, cmd.Aliases[0], cmd.Help);
                result = string.Empty;
            }
            else
            {
                result = cmd.Apply(args);
                if (!string.IsNullOrEmpty(cmd.Data))
                    AppendExecutorData(ref executorData, cmd.Aliases[0], cmd.Data!);
            }

            sw.Stop();
            OnCommandExecuted?.Invoke(cmd.Aliases[0], args, result, sw.Elapsed);

            return result;
        }
        catch (Exception ex)
        {
            sw.Stop();
            var errorMsg = $"Ошибка выполнения команды: {ex.Message}";
            AppendExecutorData(ref executorData, cmd.Aliases[0], errorMsg);
            return string.Empty;
        }
    }

    private async Task<string> ExecuteCommandAsync(string commandFull, string executorData,
        IReadOnlyDictionary<string, ICommand> commands,
        CancellationToken cancellationToken, int depth = 0)
    {
        if (depth >= maxNestedDepth)
            return commandOpen + commandFull + commandClose;

        var nestedOpenIndex = commandFull.IndexOf(commandOpen, StringComparison.InvariantCulture);
        if (nestedOpenIndex >= 0)
        {
            var nestedCloseIndex = commandFull.IndexOf(commandClose, nestedOpenIndex, StringComparison.InvariantCulture);
            if (nestedCloseIndex > nestedOpenIndex)
            {
                var before = commandFull[..nestedOpenIndex];
                var nested = commandFull[(nestedOpenIndex + commandOpen.Length)..nestedCloseIndex];
                var after = commandFull[(nestedCloseIndex + commandClose.Length)..];

                var nestedResult = await ExecuteCommandAsync(nested, executorData, commands, cancellationToken, depth + 1);
                commandFull = before + nestedResult + after;
            }
        }

        var spaceIndex = commandFull.IndexOf(' ');
        string command, args;
        if (spaceIndex == -1)
        {
            command = commandFull.Trim();
            args = string.Empty;
        }
        else
        {
            command = commandFull[..spaceIndex].Trim();
            args = commandFull[(spaceIndex + 1)..].Trim();
        }

        if (!commands.TryGetValue(command, out var cmd))
            return commandOpen + commandFull + commandClose;

        var sw = Stopwatch.StartNew();
        string result;

        try
        {
            if (args.Equals("help", StringComparison.InvariantCultureIgnoreCase))
            {
                result = string.Empty;
            }
            else
            {
                result = await cmd.ApplyAsync(args, cancellationToken);
            }

            sw.Stop();
            OnCommandExecuted?.Invoke(cmd.Aliases[0], args, result, sw.Elapsed);

            return result;
        }
        catch
        {
            sw.Stop();
            return string.Empty;
        }
    }

    private static void AppendExecutorData(ref string executorData, string commandName, string data)
    {
        if (string.IsNullOrEmpty(executorData))
            executorData = $"{commandName}: {data}";
        else
            executorData += $"\n{commandName}: {data}";
    }
}