using IgdrasilEngine.Engine.Runtime.Task.Tasks;

namespace IgdrasilEngine.Engine.Runtime.Task;

/// <summary>
/// Группа задач для совместного выполнения и отслеживания прогресса
/// </summary>
public class TaskGroup : IDisposable
{
    /// <summary>
    /// Список задач в группе
    /// </summary>
    private readonly List<ITask> _tasks = [];
    /// <summary>
    /// Счетчик для отслеживания завершения всех задач
    /// </summary>
    private CountdownEvent? _countdown;
    /// <summary>
    /// Блокировка для потокобезопасного доступа к задачам и состоянию выполнения
    /// </summary>
    private readonly object _lock = new();
    /// <summary>
    /// Флаг, указывающий, выполняется ли группа задач в данный момент
    /// </summary>
    private bool _isExecuting;
    
    /// <summary>
    /// Общее количество задач в группе
    /// </summary>
    public int TotalTasks => _tasks.Count;
    /// <summary>
    /// Количество завершенных задач
    /// </summary>
    public int CompletedTasks { get; private set; }
    /// <summary>
    /// Флаг, указывающий, завершены ли все задачи в группе
    /// </summary>
    public bool IsCompleted => CompletedTasks >= TotalTasks;
    
    /// <summary>
    /// Добавляет задачу в группу
    /// </summary>
    /// <param name="task">Задача для добавления</param>
    /// <returns>Текущая группа задач</returns>
    /// <exception cref="InvalidOperationException">Выбрасывается, если попытаться добавить задачу в группу, которая уже выполняется</exception>
    public TaskGroup Add(ITask task)
    {
        if (_isExecuting)
            throw new InvalidOperationException("Cannot add tasks to a group that is already executing");
        
        lock (_lock)
        {
            _tasks.Add(task);
        }
        return this;
    }
    
    /// <summary>
    /// Добавляет простую задачу из действия в группу
    /// </summary>
    /// <param name="action">Действие для выполнения в задаче</param>
    /// <param name="priority">Приоритет задачи</param>
    /// <returns>Текущая группа задач</returns>
    public TaskGroup Add(Action action, TaskPriority priority = TaskPriority.Normal)
    {
        return Add(new SimpleTask(action, () => true, () => false, false)
        {
            Priority = priority
        });
    }
    
    /// <summary>
    /// Запускает выполнение всех задач в группе
    /// </summary>
    /// <exception cref="InvalidOperationException">Выбрасывается, если попытаться запустить группу задач, которая уже выполняется</exception>
    public void Execute()
    {
        if (_isExecuting)
            throw new InvalidOperationException("Task group is already executing");
        
        _isExecuting = true;
        _countdown = new CountdownEvent(_tasks.Count);
        CompletedTasks = 0;
        
        foreach (var task in _tasks)
        {
            TaskManager.AddTask(new WrappedTask(task, OnTaskComplete));
        }
    }
    
    /// <summary>
    /// Обрабатывает завершение задачи в группе
    /// </summary>
    /// <param name="task">Завершенная задача</param>
    private void OnTaskComplete(ITask task)
    {
        lock (_lock)
        {
            CompletedTasks++;
        }
        _countdown?.Signal();
    }
    
    /// <summary>
    /// Ожидает завершения всех задач в группе
    /// </summary>
    /// <exception cref="InvalidOperationException">Выбрасывается, если попытаться ожидать задачи в группе, которая еще не была запущена</exception>
    public void WaitAll()
    {
        if (!_isExecuting)
            throw new InvalidOperationException("Task group has not been executed yet");
        
        _countdown?.Wait();
    }
    /// <summary>
    /// Ожидает завершения всех задач в группе с таймаутом
    /// </summary>
    /// <param name="timeout">Время ожидания</param>
    /// <returns>Возвращает true, если все задачи завершились в течение таймаута, иначе false</returns>
    /// <exception cref="InvalidOperationException">Выбрасывается, если попытаться ожидать задачи в группе, которая еще не была запущена</exception>
    public bool WaitAll(TimeSpan timeout)
    {
        if (!_isExecuting)
            throw new InvalidOperationException("Task group has not been executed yet");
        
        return _countdown?.Wait(timeout) ?? false;
    }
    
    /// <summary>
    /// Асинхронно ожидает завершения всех задач в группе
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию ожидания</returns>
    /// <exception cref="InvalidOperationException">Выбрасывается, если попытаться ожидать задачи в группе, которая еще не была запущена</exception>
    public async System.Threading.Tasks.Task WaitAllAsync()
    {
        if (!_isExecuting)
            throw new InvalidOperationException("Task group has not been executed yet");
        
        await System.Threading.Tasks.Task.Run(() => _countdown?.Wait());
    }
    
    /// <summary>
    /// Освобождает ресурсы, используемые группой задач
    /// </summary>
    public void Dispose()
    {
        _countdown?.Dispose();
        GC.SuppressFinalize(this);
    }
    
    /// <summary>
    /// Обертка для задачи, которая вызывает обратный вызов при завершении
    /// </summary>
    private class WrappedTask : ITask
    {
        /// <summary>
        /// Внутренняя задача, которую оборачиваем
        /// </summary>
        private readonly ITask _innerTask;
        /// <summary>
        /// Обратный вызов при завершении задачи
        /// </summary>
        private readonly Action<ITask> _onComplete;
        
        /// <summary>
        /// Создает обертку для задачи с обратным вызовом при завершении
        /// </summary>
        /// <param name="innerTask">Внутренняя задача, которую оборачиваем</param>
        /// <param name="onComplete">Обратный вызов при завершении задачи</param>
        public WrappedTask(ITask innerTask, Action<ITask> onComplete)
        {
            _innerTask = innerTask;
            _onComplete = onComplete;
        }

        /// <summary>
        /// Имя задачи
        /// </summary>
        public string Name
        {
            get => _innerTask.Name;
            set => _innerTask.Name = value;
        }
        /// <summary>
        /// Нужно ли ждать завершения задачи
        /// </summary>
        public bool NeedWait => _innerTask.NeedWait;
        /// <summary>
        /// Приоритет задачи
        /// </summary>
        public TaskPriority Priority => _innerTask.Priority;
        /// <summary>
        /// Категория задачи
        /// </summary>
        public TaskCategory Category => _innerTask.Category;
        /// <summary>
        /// Токен отмены задачи
        /// </summary>
        public CancellationToken? CancellationToken => _innerTask.CancellationToken;
        
        /// <summary>
        /// Выполняет задачу и вызывает обратный вызов при завершении
        /// </summary>
        public void Execute()
        {
            try
            {
                _innerTask.Execute();
            }
            finally
            {
                _onComplete(_innerTask);
            }
        }
        
        /// <summary>
        /// Проверяет, можно ли выполнить задачу
        /// </summary>
        /// <returns>True, если задачу можно выполнить, иначе false</returns>
        public bool CanExecute() => _innerTask.CanExecute();
        /// <summary>
        /// Проверяет, истекло ли время выполнения задачи
        /// </summary>
        /// <returns>True, если время выполнения задачи истекло, иначе false</returns>
        public bool IsExpired() => _innerTask.IsExpired();
        /// <summary>
        /// Отменяет выполнение задачи
        /// </summary>
        public void OnCancel() => _innerTask.OnCancel();
    }
}
