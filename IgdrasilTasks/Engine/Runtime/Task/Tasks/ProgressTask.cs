using IgdrasilEngine.Engine.Mathematics;

namespace IgdrasilEngine.Engine.Runtime.Task.Tasks;

/// <summary>
/// Базовый класс для задач, которые могут сообщать о прогрессе выполнения
/// </summary>
public abstract class ProgressTask : IProgressReportingTask
{
    /// <summary>
    /// Текущий прогресс задачи (от 0 до 1)
    /// </summary>
    private float _progress;
    /// <summary>
    /// Текущая операция задачи
    /// </summary>
    private string _currentOperation = "";

    /// <summary>
    /// Имя задачи
    /// </summary>
    public string Name { get; set; } = "ProgressTask";
    /// <summary>
    /// Флаг, указывающий, нужно ли ждать завершения задачи
    /// </summary>
    public bool NeedWait { get; protected set; }
    /// <summary>
    /// Приоритет задачи
    /// </summary>
    public TaskPriority Priority { get; set; } = TaskPriority.Normal;
    /// <summary>
    /// Категория задачи
    /// </summary>
    public TaskCategory Category { get; set; } = TaskCategory.General;
    /// <summary>
    /// Токен отмены задачи
    /// </summary>
    public CancellationToken? CancellationToken { get; set; }

    /// <summary>
    /// Текущий прогресс задачи (от 0 до 1)
    /// </summary>
    public float Progress => _progress;
    /// <summary>
    /// Текущая операция задачи
    /// </summary>
    public string CurrentOperation => _currentOperation;

    /// <summary>
    /// Событие изменения прогресса задачи
    /// </summary>
    public event Action<float>? ProgressChanged;
    /// <summary>
    /// Событие изменения текущей операции задачи
    /// </summary>
    public event Action<string>? OperationChanged;

    /// <summary>
    /// Устанавливает прогресс задачи
    /// </summary>
    /// <param name="progress">Прогресс выполнения задачи (от 0 до 1)</param>
    protected void SetProgress(float progress)
    {
        _progress = progress.Clamp(0f, 1f);
        ProgressChanged?.Invoke(_progress);
        TaskManager.ChangeTaskProgress(this);
    }

    /// <summary>
    /// Устанавливает текущую операцию задачи
    /// </summary>
    /// <param name="operation">Описание текущей операции</param>
    protected void SetOperation(string operation)
    {
        _currentOperation = operation;
        OperationChanged?.Invoke(_currentOperation);
    }

    /// <summary>
    /// Выполняет задачу
    /// </summary>
    public abstract void Execute();
    /// <summary>
    /// Проверяет, может ли задача быть выполнена
    /// </summary>
    /// <returns>True, если задача может быть выполнена, иначе False</returns>
    public virtual bool CanExecute() => true;
    /// <summary>
    /// Проверяет, истекла ли задача
    /// </summary>
    /// <returns>True, если задача истекла, иначе False</returns>
    public virtual bool IsExpired() => false;
    /// <summary>
    /// Вызывается при отмене задачи
    /// </summary>
    public virtual void OnCancel() { }
}

/// <summary>
/// Базовый класс для задач, которые могут сообщать о прогрессе выполнения и возвращать результат
/// </summary>
/// <typeparam name="T">Тип результата задачи</typeparam>
public abstract class ProgressTask<T> : IProgressReportingTask, ITask<T>
{
    /// <summary>
    /// Текущий прогресс задачи (от 0 до 1)
    /// </summary>
    private float _progress;
    /// <summary>
    /// Текущая операция задачи
    /// </summary>
    private string _currentOperation = "";
    /// <summary>
    /// Результат выполнения задачи
    /// </summary>
    private T? _result;

    /// <summary>
    /// Имя задачи
    /// </summary>
    public string Name { get; set; } = "ProgressTask<T>";
    /// <summary>
    /// Флаг, указывающий, нужно ли ждать завершения задачи
    /// </summary>
    public bool NeedWait { get; protected set; }
    /// <summary>
    /// Приоритет задачи
    /// </summary>
    public TaskPriority Priority { get; set; } = TaskPriority.Normal;
    /// <summary>
    /// Категория задачи
    /// </summary>
    public TaskCategory Category { get; set; } = TaskCategory.General;
    /// <summary>
    /// Токен отмены задачи
    /// </summary>
    public CancellationToken? CancellationToken { get; set; }

    /// <summary>
    /// Текущий прогресс задачи (от 0 до 1)
    /// </summary>
    public float Progress => _progress;
    /// <summary>
    /// Текущая операция задачи
    /// </summary>
    public string CurrentOperation => _currentOperation;
    /// <summary>
    /// Результат выполнения задачи
    /// </summary>
    public T Result => _result!;

    /// <summary>
    /// Событие изменения прогресса задачи
    /// </summary>
    public event Action<float>? ProgressChanged;
    /// <summary>
    /// Событие изменения текущей операции задачи
    /// </summary>
    public event Action<string>? OperationChanged;

    /// <summary>
    /// Устанавливает прогресс задачи
    /// </summary>
    /// <param name="progress">Прогресс выполнения задачи (от 0 до 1)</param>
    protected void SetProgress(float progress)
    {
        _progress = progress.Clamp(0f, 1f);
        ProgressChanged?.Invoke(_progress);
        TaskManager.ChangeTaskProgress(this);
    }

    /// <summary>
    /// Устанавливает текущую операцию задачи
    /// </summary>
    /// <param name="operation">Описание текущей операции</param>
    protected void SetOperation(string operation)
    {
        _currentOperation = operation;
        OperationChanged?.Invoke(_currentOperation);
    }

    /// <summary>
    /// Устанавливает результат выполнения задачи
    /// </summary>
    /// <param name="result">Результат выполнения задачи</param>
    protected void SetResult(T result) => _result = result;

    /// <summary>
    /// Выполняет задачу
    /// </summary>
    public abstract void Execute();
    /// <summary>
    /// Проверяет, может ли задача быть выполнена
    /// </summary>
    /// <returns>True, если задача может быть выполнена, иначе False</returns>
    public virtual bool CanExecute() => true;
    /// <summary>
    /// Проверяет, истекла ли задача
    /// </summary>
    /// <returns>True, если задача истекла, иначе False</returns>
    public virtual bool IsExpired() => false;
    /// <summary>
    /// Вызывается при отмене задачи
    /// </summary>
    public virtual void OnCancel() { }
}
