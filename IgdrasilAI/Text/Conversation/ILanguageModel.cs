namespace IgdrasilEngine.Engine.AI.Text.Conversation;

/// <summary>
/// Интерфейс потоковой языковой модели для агентов.
/// </summary>
public interface ILanguageModel<T>
{
    void StartGeneration(IEnumerable<T> input) =>
        StartGenerationAsync(input).Wait();

    Task StartGenerationAsync(IEnumerable<T> input);

    event Action<T> OnNextToken;
}