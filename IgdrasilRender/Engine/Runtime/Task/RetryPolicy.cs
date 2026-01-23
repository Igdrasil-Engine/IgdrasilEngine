namespace IgdrasilEngine.Engine.Runtime.Task;

public class RetryPolicy
{
    public int MaxRetries { get; set; } = 3;
    public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(1);
    public Func<Exception, bool>? ShouldRetry { get; set; }
    public Func<int, TimeSpan>? BackoffStrategy { get; set; }
    
    public static RetryPolicy Default => new()
    {
        MaxRetries = 3,
        RetryDelay = TimeSpan.FromSeconds(1)
    };
    
    public static RetryPolicy ExponentialBackoff(int maxRetries = 5) => new()
    {
        MaxRetries = maxRetries,
        BackoffStrategy = attempt => TimeSpan.FromSeconds(1 << attempt)
    };
    
    public static RetryPolicy NetworkRetry => new()
    {
        MaxRetries = 5,
        RetryDelay = TimeSpan.FromSeconds(2),
        ShouldRetry = ex => ex is IOException or TimeoutException,
        BackoffStrategy = attempt => TimeSpan.FromSeconds(System.Math.Min(1 << attempt, 30))
    };
    
    public TimeSpan GetDelayForAttempt(int attempt)
    {
        if (BackoffStrategy != null)
            return BackoffStrategy(attempt);
        return RetryDelay;
    }
}
