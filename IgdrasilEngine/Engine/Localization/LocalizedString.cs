using IgdrasilEngine.Engine.ECS.Events;

namespace IgdrasilEngine.Engine.Localization;

public class LocalizedString
{
    public string Text { get; }
    public event Action<string>? OnChanged;
}