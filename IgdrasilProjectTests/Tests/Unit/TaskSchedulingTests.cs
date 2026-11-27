using System.Diagnostics;
using IgdrasilEngine.Engine.Runtime.Task;
using IgdrasilEngine.Engine.Runtime.Task.Tasks;
using IgdrasilEngine.Engine.SceneManagement;
using EngineCancellation = IgdrasilEngine.Engine.Runtime.Task.CancellationToken;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture, NonParallelizable]
public class TaskSchedulingTests
{
    [SetUp]
    public void StartTasks() => TaskManager.Initialize(null);

    [TearDown]
    public void StopTasks() => TaskManager.Shutdown();

    [Test]
    public void DelayedTaskWaitsWithoutPollingAndDoesNotBlockReadyWork()
    {
        using var ready = new ManualResetEventSlim();
        using var delayed = new ManualResetEventSlim();
        var checks = 0;
        var calls = 0;
        var clock = Stopwatch.StartNew();
        TaskManager.AddTask(new DelayedTask(() => { Interlocked.Increment(ref calls); delayed.Set(); },
            DateTime.Now.AddMilliseconds(250), () => { Interlocked.Increment(ref checks); return false; }, true));
        TaskManager.AddTask(() => ready.Set());
        Assert.That(ready.Wait(TimeSpan.FromSeconds(1)), Is.True);
        Assert.That(delayed.Wait(TimeSpan.FromMilliseconds(50)), Is.False);
        Assert.That(Volatile.Read(ref checks), Is.LessThanOrEqualTo(2), "Waiting must not hot-poll expiration.");
        Assert.That(delayed.Wait(TimeSpan.FromSeconds(2)), Is.True);
        Assert.That(clock.ElapsedMilliseconds, Is.GreaterThanOrEqualTo(200));
        Assert.That(TaskManager.Wait(TimeSpan.FromSeconds(1)), Is.True);
        Assert.That(calls, Is.EqualTo(1));
    }

    [Test]
    public void EarlierDeadlineWakesTimerAheadOfExistingLateTask()
    {
        using var ready = new ManualResetEventSlim();
        TaskManager.AddTask(new DelayedTask(() => throw new Exception("Late task should not run"),
            DateTime.Now.AddMinutes(1), () => false, false));
        TaskManager.AddTask(new DelayedTask(() => ready.Set(), DateTime.Now.AddMilliseconds(40), () => false, true));
        Assert.That(ready.Wait(TimeSpan.FromSeconds(1)), Is.True);
    }

    [Test]
    public void TerminalFailuresExpirationAndCancellationLeaveActiveSet()
    {
        var executed = 0;
        var token = new EngineCancellation();
        token.Cancel();
        TaskManager.AddTask(new SimpleTask(() => throw new InvalidOperationException("Expected failure"), () => true, () => false, true));
        TaskManager.AddTask(new SimpleTask(() => Interlocked.Increment(ref executed), () => true, () => true, true));
        TaskManager.AddTask(new DelayedTask(() => Interlocked.Increment(ref executed), DateTime.Now, () => false, true)
            { CancellationToken = token });
        Assert.That(TaskManager.Wait(TimeSpan.FromSeconds(1)), Is.True);
        Assert.That(executed, Is.Zero);
        Assert.That(TaskManager.GetActiveTasks(), Is.Empty);
    }

    [Test]
    public void ConditionalTaskPreservesCallbackWithoutBusyLoop()
    {
        var checks = 0;
        var enabled = 0;
        var calls = 0;
        TaskManager.AddTask(new SimpleTask(() => Interlocked.Increment(ref calls),
            () => { Interlocked.Increment(ref checks); return Volatile.Read(ref enabled) != 0; }, () => false, true));
        Thread.Sleep(60);
        Volatile.Write(ref enabled, 1);
        Assert.That(TaskManager.Wait(TimeSpan.FromSeconds(1)), Is.True);
        Assert.That(checks, Is.LessThan(40));
        Assert.That(calls, Is.EqualTo(1));
    }

    [Test]
    public void CollectionStartupWaitsForStartupButNotItsPersistentLoop()
    {
        var system = new BackgroundLoopTestSystem();
        var collection = new Collection();
        collection.Systems.Add(system);
        using var watchdog = new System.Threading.Timer(_ => system.Stop(), null, 1500, Timeout.Infinite);
        var clock = Stopwatch.StartNew();
        try
        {
            collection.Start();
            Assert.That(clock.ElapsedMilliseconds, Is.LessThan(1000), "Startup must not wait for the watchdog to stop the service.");
            Assert.That(system.Started, Is.True);
            Assert.That(TaskManager.GetActiveTasks(), Is.Not.Empty);
            Assert.That(SpinWait.SpinUntil(() => Volatile.Read(ref system.Calls) >= 2, 1000), Is.True);
        }
        finally { system.Stop(); collection.End(); }
        Assert.That(SpinWait.SpinUntil(() => !TaskManager.GetActiveTasks().Any(), 1000), Is.True);
        var stoppedCount = Volatile.Read(ref system.Calls);
        Thread.Sleep(80);
        Assert.That(Volatile.Read(ref system.Calls), Is.EqualTo(stoppedCount));
    }

    [Test]
    public void WaitBarriersDrainReadyWorkWithoutWaitingForConditionsOrDeadlines()
    {
        var readyCalls = 0;
        var blockedCalls = 0;
        TaskManager.AddTask(new DelayedTask(() => Interlocked.Increment(ref blockedCalls),
            DateTime.Now.AddMinutes(1), () => false, true));
        TaskManager.AddTask(new SimpleTask(() => Interlocked.Increment(ref blockedCalls), () => false, () => false, true));
        TaskManager.AddTask(() => Interlocked.Increment(ref readyCalls), needWait: true);
        var clock = Stopwatch.StartNew();
        TaskManager.WaitAll();
        Assert.That(clock.ElapsedMilliseconds, Is.LessThan(1000));
        Assert.That(readyCalls, Is.EqualTo(1));
        Assert.That(blockedCalls, Is.Zero);
        Assert.That(TaskManager.Wait(TimeSpan.FromMilliseconds(100)), Is.True);
        TaskManager.Wait();
        Assert.That(TaskManager.GetActiveTasks().Count(), Is.EqualTo(2));
    }

    [Test]
    public void BarrierStillWaitsForRunningWorkWhenItsConditionChanges()
    {
        using var started = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var enabled = 1;
        TaskManager.AddTask(new SimpleTask(() => { started.Set(); release.Wait(TimeSpan.FromSeconds(2)); },
            () => Volatile.Read(ref enabled) != 0, () => false, true));
        Assert.That(started.Wait(TimeSpan.FromSeconds(1)), Is.True);
        Volatile.Write(ref enabled, 0);
        Assert.That(TaskManager.Wait(TimeSpan.FromMilliseconds(30)), Is.False);
        release.Set();
        Assert.That(TaskManager.Wait(TimeSpan.FromSeconds(1)), Is.True);
    }

    [Test]
    public void RenderConditionDoesNotHoldBarrierAndRetainsCompletionAfterBecomingReady()
    {
        var enabled = false;
        var calls = 0;
        var task = new SimpleTask(() => calls++, () => enabled, () => false, true) { Category = TaskCategory.Render };
        TaskManager.AddTask(task);
        TaskManager.WaitAll();
        Assert.That(calls, Is.Zero);
        Assert.That(TaskManager.IsTaskActive(task), Is.True);
        enabled = true;
        TaskManager.WaitAll();
        Assert.That(calls, Is.EqualTo(1));
        Assert.That(TaskManager.IsTaskActive(task), Is.False);
    }

    [Test]
    public void ShutdownDiscardsFutureTasksPromptly()
    {
        TaskManager.AddTask(new DelayedTask(() => throw new Exception("Must not run"), DateTime.Now.AddHours(1), () => false, false));
        var clock = Stopwatch.StartNew();
        TaskManager.Shutdown();
        Assert.That(clock.ElapsedMilliseconds, Is.LessThan(1000));
        Assert.That(TaskManager.GetActiveTasks(), Is.Empty);
    }
}
