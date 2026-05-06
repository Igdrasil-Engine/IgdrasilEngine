using System.Collections.Concurrent;

namespace IgdrasilEngine.Engine.AI.Text.Metrics;

public class DefaultAgentMetrics : IAgentMetrics
{
    private int _totalGenerations;
    private int _totalTokens;
    private int _totalCommands;
    private int _totalErrors;
    private int _totalCancellations;
    private long _totalGenerationTimeTicks;
    private readonly ConcurrentDictionary<string, int> _commandUsage = new();

    public void RecordGeneration(TimeSpan duration, int tokenCount, int contextSize)
    {
        Interlocked.Increment(ref _totalGenerations);
        Interlocked.Add(ref _totalTokens, tokenCount);
        Interlocked.Add(ref _totalGenerationTimeTicks, duration.Ticks);
    }

    public void RecordCommandExecution(string commandName, TimeSpan duration, bool success)
    {
        if (success)
        {
            Interlocked.Increment(ref _totalCommands);
            _commandUsage.AddOrUpdate(commandName, 1, (_, count) => count + 1);
        }
    }

    public void RecordError(string errorType, string context)
    {
        Interlocked.Increment(ref _totalErrors);
    }

    public void RecordCancellation()
    {
        Interlocked.Increment(ref _totalCancellations);
    }

    public AgentMetricsSnapshot GetSnapshot()
    {
        var totalTime = TimeSpan.FromTicks(Interlocked.Read(ref _totalGenerationTimeTicks));
        var avgTime = _totalGenerations > 0
            ? TimeSpan.FromTicks(totalTime.Ticks / _totalGenerations)
            : TimeSpan.Zero;

        return new AgentMetricsSnapshot(
            _totalGenerations,
            _totalTokens,
            _totalCommands,
            _totalErrors,
            _totalCancellations,
            totalTime,
            avgTime,
            new Dictionary<string, int>(_commandUsage)
        );
    }
}