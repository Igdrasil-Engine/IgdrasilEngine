using IgdrasilEngine.Engine.Runtime.Tasks;

namespace IgdrasilEngine.Engine.Runtime;

public static class TaskManager
{
    private static Queue<ITask> _workerWaitlist = new();
    private static ThreadPool[] _workerPools;
    
    private static Queue<ITask> _renderWaitlist = new();
    private static ThreadPool _renderPool;

    
    public static void Init(int workerThreads)
    {
        _workerPools = new ThreadPool[workerThreads];
        for (var i = 0; i < _workerPools.Length; i++)
            _workerPools[i] = new ThreadPool($"Worker-{i}");
        _renderPool = new ThreadPool("RenderThread");
    }
    public static void Start()
    {
        foreach (var workerPool in _workerPools)
            workerPool.Start();
        _renderPool.Start();
    }
    public static void Stop()
    {
        foreach (var workerPool in _workerPools)
            workerPool.Stop();
        _renderPool.Stop();
    }

    public static void AddTask(ITask task)
    {
        _workerWaitlist.Enqueue(task);
    }
    public static void AddTask(Action task)
    {
        _workerWaitlist.Enqueue(new SimpleTask(task, AlwaysTrue));
    }
    public static void AddTask(Action task, Func<bool> condition)
    {
        _workerWaitlist.Enqueue(new SimpleTask(task, condition));
    }
    public static void AddRenderTask(ITask task)
    {
        _renderWaitlist.Enqueue(task);
    }

    private static bool AlwaysTrue()
    {
        return true;
    }
    
    public static void Update()
    {
        if (_renderPool.IsTasksRequested)
        {
            _renderPool.AddTasks(_renderWaitlist);
            _renderWaitlist.Clear();
        }

        foreach (var workerPool in _workerPools)
            if (workerPool.IsTasksRequested)
            {
                var updated = false;
                var rate = workerPool.Tps;
                while (rate >= 0 && _workerWaitlist.TryDequeue(out var task))
                {
                    workerPool.AddTask(task);
                    rate--;
                    updated = true;
                }
                if (updated) workerPool.ConfirmRequest();
                if (_workerWaitlist.Count == 0) break;
            }
    }

    private class ThreadPool
    {
        private bool _running;
        private readonly Thread _thread;
        private readonly Queue<ITask> _tasks = new();
        private readonly List<ITask> _waitlist = new();
        private long _lastRequestTime;
        private int _executedTasks;
        private bool _requested;
        public bool IsTasksRequested
        {
            get => _requested;
            private set
            {
                _requested = value;
                Tps = _executedTasks / TimeSpan.FromTicks(DateTime.Now.Ticks - _lastRequestTime).TotalSeconds;
                _lastRequestTime = DateTime.Now.Ticks;
                _executedTasks = 0;
            }
        }

        public double Tps { get; private set; }

        public ThreadPool(string threadName)
        {
            _thread = new Thread(ThreadStart)
            {
                Name = threadName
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
        public void AddTasks(IEnumerable<ITask> tasks)
        {
            foreach (var task in tasks)
                AddTask(task);
        }

        public void ConfirmRequest()
        {
            IsTasksRequested = false;
        }

        public void Start()
        {
            _thread.Start();
        }
        public void Stop()
        {
            _running = false;
            IsTasksRequested = true;
        }

        private void ThreadStart()
        {
            while (_running) Update();
        }
        private void Update()
        {
            if (IsTasksRequested) return;
            if (_tasks.TryDequeue(out var task))
            {
                do
                {
                    if (task.CanExecute())
                    {
                        task.Execute();
                        _executedTasks++;
                    }
                    else _waitlist.Add(task);
                } while (_tasks.TryDequeue(out task));
                
                if (_waitlist.Count == 0)
                    IsTasksRequested = true;
                else
                {
                    _waitlist.ForEach(task => _tasks.Enqueue(task));
                    _waitlist.Clear();
                }
            }
            else IsTasksRequested = true;
        }
    }
}