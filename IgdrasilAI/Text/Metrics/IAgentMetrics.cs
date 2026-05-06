namespace IgdrasilEngine.Engine.AI.Text.Metrics;

public interface IAgentMetrics
{
    void RecordGeneration(TimeSpan duration, int tokenCount, int contextSize);
    void RecordCommandExecution(string commandName, TimeSpan duration, bool success);
    void RecordError(string errorType, string context);
    void RecordCancellation();

    AgentMetricsSnapshot GetSnapshot();
}

public record AgentMetricsSnapshot(
    int TotalGenerations,
    int TotalTokens,
    int TotalCommands,
    int TotalErrors,
    int TotalCancellations,
    TimeSpan TotalGenerationTime,
    TimeSpan AverageGenerationTime,
    Dictionary<string, int> CommandUsage
);