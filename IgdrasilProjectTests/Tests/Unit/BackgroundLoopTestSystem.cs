using IgdrasilEngine.Engine.Runtime.Task;
using IgdrasilEngine.Engine.Runtime.Task.Tasks;

namespace IgdrasilProjectTests.Tests.Unit;

internal sealed class BackgroundLoopTestSystem : IgdrasilEngine.Engine.ECS.System
{
    private int _stopped;
    public int Calls;
    public bool Started;

    public override void OnStartScene()
    {
        Started = true;
        Next();
    }

    private void Next()
    {
        if (Volatile.Read(ref _stopped) != 0) return;
        Interlocked.Increment(ref Calls);
        TaskManager.AddTask(new DelayedTask(Next, DateTime.Now.AddMilliseconds(30), () => false, false));
    }

    public void Stop() => Volatile.Write(ref _stopped, 1);
    public override void OnEndScene() => Stop();
}
