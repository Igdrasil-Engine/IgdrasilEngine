using System.Text;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Runtime.Task.Tasks;

namespace IgdrasilEngine.Engine.Runtime.Task;

public static class TaskManager
{
    // TODO: Worker reworking)
    // TODO: !!! Rewrite (weak balancing) !!!
    private const double MinTpsChangeRate = 0.1;
    private const double MaxTpsChangeRate = 0.5;
    private static readonly Queue<ITask> WorkerWaitlist = new();
    private static ThreadPool[] _workerPools;
    
    private static readonly Queue<ITask> RenderWaitlist = new();
    private static readonly List<ITask> RenderTasks = [];
    
    private static readonly Queue<int> RequestCycle = new();
    private static (double rate, bool updated)[] _workerRates;
    
    
    public static void Initialize()
    {
        Igdrasil.Logger.Info("Task Manager initialization started...");
        var threads = 16;
        _workerPools = new ThreadPool[threads];
        _workerRates = new (double, bool)[threads];
        for (var i = 0; i < _workerPools.Length; i++)
        {
            var rate = (double) i / (_workerPools.Length - 1);
            rate = MinTpsChangeRate + (MaxTpsChangeRate - MinTpsChangeRate) * rate;
            _workerPools[i] = new ThreadPool($"Worker {i}", rate);
            Igdrasil.Logger.Info($"{_workerPools[i].Name} initialized!");
        }

        Thread.CurrentThread.Name = "Render Thread";
        Igdrasil.Logger.Info("Task Manager initialized!");
    }
    private static void Remove<T>(this Queue<T> queue, T itemToRemove) where T : class
    {
        var list = queue.ToList();
        queue.Clear();
        foreach (var item in list.Where(item => item != itemToRemove))
            queue.Enqueue(item);
    }
    
    public static void Start()
    {
        foreach (var workerPool in _workerPools)
            workerPool.Start();
        
        Igdrasil.Logger.Info("Task Manager started!");
    }
    public static void Stop()
    {
        foreach (var workerPool in _workerPools)
            workerPool.Stop();
    }

    public static void AddTask(ITask task)
    {
        WorkerWaitlist.Enqueue(task);
    }
    public static void CancelTask(ITask task)
    {
        WorkerWaitlist.Remove(task);
        foreach (var workerPool in _workerPools)
            workerPool.CancelTask(task);
        
    }
    public static void AddTask(Action task, Func<bool> condition, Func<bool> expires)
    {
        AddTask(new SimpleTask(task, condition, expires, false));
    }
    public static void AddTask(Action task, Func<bool> condition)
    {
        AddTask(new SimpleTask(task, condition, () => false, false));
    }
    public static void AddTask(Action task, bool needWait = false)
    {
        AddTask(new SimpleTask(task, () => true, () => false, needWait));
    }
    public static void AddRenderTask(ITask task)
    {
        RenderWaitlist.Enqueue(task);
    }
    public static void AddRenderTask(Action task)
    {
        AddRenderTask(new SimpleTask(task, () => true, () => false, false));
    }
    
    public static void Update()
    {
        RequestCycle.Clear();
        for (var i = 0; i < _workerPools.Length; i++)
            if (_workerPools[i].IsTasksRequested)
            {
                RequestCycle.Enqueue(i);
                _workerRates[i] = (_workerPools[i].Tps, false);
            }

        while (RequestCycle.TryDequeue(out var i))
        {
            var workerPool = _workerPools[i];
            if (_workerRates[i].rate < 0) continue;
            if (!WorkerWaitlist.TryDequeue(out var task)) break;
            workerPool.AddTask(task);
            _workerRates[i] = (_workerRates[i].rate - 1, true);
            RequestCycle.Enqueue(i);
        }
        for (var i = 0; i < _workerRates.Length; i++)
            if (_workerRates[i].updated)
            {
                var workerPool = _workerPools[i];
                Igdrasil.Logger.Debug("{0} request more tasks! TPS: {1:f2}", 
                    workerPool.Name, workerPool.Tps);
                workerPool.CompleteRequest();
            }
        

        // foreach (var workerPool in _workerPools)
        //     if (workerPool.IsTasksRequested)
        //     {
        //         var updated = false;
        //         var rate = workerPool.Tps;
        //         while (rate >= 0 && _workerWaitlist.TryDequeue(out var task))
        //         {
        //             if (task == null) continue;
        //             workerPool.AddTask(task);
        //             rate--;
        //             updated = true;
        //         }
        //
        //         if (updated)
        //         {
        //             // Debug console writer
        //             Console.WriteLine($"{workerPool.Name} request more tasks! TPS: {workerPool.Tps:f2}");
        //             workerPool.CompleteRequest();
        //         }
        //         if (_workerWaitlist.Count == 0) break;
        //     }
    }

    public static void WaitAll()
    {
        while (WorkerWaitlist.Count > 0 || _workerPools.Any(pool => !pool.IsTasksRequested))
            Update();
    }

    public static void Wait()
    {
        while (WorkerWaitlist.Any(task => task.NeedWait) || _workerPools.Any(pool => pool.NeedWait))
            Update();
    }

    public static void RenderUpdate()
    {
        while (RenderWaitlist.TryDequeue(out var task))
        {
            if (task == null || task.IsExpired()) continue;
            if (task.CanExecute())
            {
                try
                {
                    task.Execute();
                }
                catch (Exception e)
                {
                    throw new EngineTaskException(null, "Exception in Render Thread", e);
                }
            }
            else RenderTasks.Add(task);
        }
        RenderTasks.ForEach(task => RenderWaitlist.Enqueue(task));
        RenderTasks.Clear();
    }

    private class ThreadPool
    {
        public string Name { get; }
        private readonly double _tpsChangeRate;
        private bool _running;
        private readonly Thread _thread;
        private readonly Queue<ITask> _tasks = new();
        private readonly List<ITask> _waitlist = [];
        private long _lastRequestTime;
        private int _executedTasks;
        private bool _requested;
        public bool IsTasksRequested
        {
            get => _requested;
            private set
            {
                _requested = value;
                if (!_requested)
                {
                    _lastRequestTime = DateTime.Now.Ticks;
                    _executedTasks = 0;
                    return;
                }
                if (_executedTasks == 0) return;
                Tps *= 1 - _tpsChangeRate;
                Tps += _tpsChangeRate * _executedTasks / TimeSpan.FromTicks(DateTime.Now.Ticks - _lastRequestTime).TotalSeconds;
            }
        }
        public bool NeedWait { get; private set; }
        public double Tps { get; private set; } = 5;
        public int TasksCount => _tasks.Count;
        public int WaitlistCount => _waitlist.Count;

        public ThreadPool(string name, double tpsChangeRate)
        {
            Name = name;
            _tpsChangeRate = tpsChangeRate;
            _thread = new Thread(ThreadStart)
            {
                Name = name
            };
            _lastRequestTime = DateTime.Now.AddMilliseconds(-1).Ticks;
            _executedTasks = 0;
            IsTasksRequested = true;
            _running = true;
        }

        public void AddTask(ITask task)
        {
            _tasks.Enqueue(task);
        }
        public void CancelTask(ITask task)
        {
            _tasks.Remove(task);
        }
        public void AddTasks(IEnumerable<ITask> tasks)
        {
            foreach (var task in tasks)
                AddTask(task);
        }

        public void CompleteRequest()
        {
            lock (this)
            {
                IsTasksRequested = false;
                Monitor.Pulse(this);
            }
        }

        public void Start()
        {
            Igdrasil.Logger.Info($"{Name} started!");
            _thread.Start();
        }
        public void Stop()
        {
            _running = false;
            lock (this)
            {
                Monitor.Pulse(this);
            }
        }

        private void ThreadStart()
        {
            while (_running) Update();
        }
        private void Update()
        {
            lock (this)
            {
                if (IsTasksRequested) return;
                if (_tasks.TryDequeue(out var task))
                {
                    NeedWait = true;
                    var waitNeeded = false;
                    do
                    {
                        if (task.IsExpired()) continue;
                        if (task.CanExecute())
                        {
                            try
                            {
                                task.Execute();
                            }
                            catch (Exception e)
                            {
                                throw new EngineTaskException(this, $"Exception in {_thread.Name}", e);
                            }

                            _executedTasks++;
                        }
                        else
                        {
                            if (task.NeedWait) waitNeeded = true;
                            _waitlist.Add(task);
                        }
                    } while (_tasks.TryDequeue(out task));

                    NeedWait = waitNeeded;
                    if (_waitlist.Count == 0)
                    {
                        IsTasksRequested = true;
                        Monitor.Wait(this);
                    }
                    else
                    {
                        _waitlist.ForEach(task => _tasks.Enqueue(task));
                        _waitlist.Clear();
                    }
                }
                else
                {
                    IsTasksRequested = true;
                    Monitor.Wait(this);
                }
            }
        }
    }
    private class EngineTaskException : IgdrasilException
    {
        private readonly ThreadPool? _pool;

        public EngineTaskException(ThreadPool? pool)
        {
            _pool = pool;
        }

        public EngineTaskException(ThreadPool? pool, string? message) : base(message)
        {
            _pool = pool;
        }

        public EngineTaskException(ThreadPool? pool, string? message, Exception? innerException) : base(message, innerException)
        {
            _pool = pool;
        }

        public override void WriteAdditionalData(StringBuilder builder)
        {
            builder.AppendLine("## Task Manager:");
            builder.AppendLine($"### Worker Waitlist Count: {WorkerWaitlist.Count}");
            builder.AppendLine($"### Worker Waitlist Count: {WorkerWaitlist.Count}");
            
            if (_pool != null)
            {
                builder.AppendLine("## Exception Thread Pool:");
                builder.AppendLine($"### Name: {_pool.Name}");
                builder.AppendLine($"### Tasks Requested: {_pool.IsTasksRequested}");
                builder.AppendLine($"### Need Wait: {_pool.NeedWait}");
                builder.AppendLine($"### TPS: {_pool.Tps}");
                builder.AppendLine($"### Waitlist Count: {_pool.TasksCount}");
                builder.AppendLine($"### Skipped Count: {_pool.WaitlistCount}");
            }
            else
            {
                builder.AppendLine("## Exception Render Pool:");
                builder.AppendLine($"### Waitlist Count: {RenderWaitlist.Count}");
                builder.AppendLine($"### Skipped Count: {RenderTasks.Count}");
                
            }
        }

        public override string[] AdditionalTags => ["Task System"];
    }
}