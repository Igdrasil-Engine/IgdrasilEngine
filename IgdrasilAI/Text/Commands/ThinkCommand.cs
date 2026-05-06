namespace IgdrasilEngine.Engine.AI.Text.Commands;

/// <summary>
/// Команда для приватных размышлений (не выводится пользователю).
/// </summary>
public class ThinkCommand : ICommand
{
    public IReadOnlyList<string> Aliases => new[] { "think", "размышление" };
    public string Description => "Личное пространство для размышлений не выводится пользователю.";
    public string Help => "Если надо подумать об ответе и не хочется показывать ход размышлений пользователю, то используя данную команду можно скрыть текст. То что здесь будет написано не отобразится пользователю, но останется в переписке.";
    public string? Data { get; private set; }

    public void Reset() => Data = null;

    public string Apply(string args) => string.Empty;
}