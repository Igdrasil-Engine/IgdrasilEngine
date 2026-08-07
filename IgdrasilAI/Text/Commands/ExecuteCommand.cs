using IgdrasilEngine.Engine.Scripting;

namespace IgdrasilEngine.Engine.AI.Text.Commands;

/// <summary>
/// Команда для выполнения небольших скриптов.
/// </summary>
public class ExecuteCommand<TResult, TInterface>(
    IScriptEngine<TResult, string, TInterface> engine,
    Func<TResult, string> stringify,
    int timeoutMs = 5000
) : ICommand where TInterface : IModuleInterface
{
    public IReadOnlyList<string> Aliases => new[] { "execute", "выполнить" };
    public string Description => $"Исполнение небольших скриптов на языке {engine.LanguageName}.";
    public string Help => $"Исполняет небольшие скрипты на языке {engine.LanguageName} и выводит возвращаемые значения скрипта пользователю. Если таких значений нет, то пользователю вернется пустая строка. Для использования просто как аргумент подать исполняемый код.";
    public string? Data { get; private set; }

    public void Reset() => Data = null;

    public string Apply(string args)
    {
        try
        {
            using var cts = new CancellationTokenSource(timeoutMs);
            var task = Task.Run(() => engine.Evaluate(args), cts.Token);

            if (!task.Wait(timeoutMs))
            {
                Data = $"Ошибка: превышен таймаут выполнения ({timeoutMs}ms)";
                return string.Empty;
            }

            Data = stringify(task.Result);
            return Data;
        }
        catch (Exception ex)
        {
            Data = $"Ошибка выполнения: {ex.Message}";
            return string.Empty;
        }
    }
}