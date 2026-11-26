using System.Text;

namespace IgdrasilEngine.Engine.Runtime.ResourceManagement;

/// <summary>
/// Менеджер ассетов для загрузки и кэширования ресурсов
/// </summary>
public interface IAssetManager
{
    /// <summary>
    /// Коллекция запрошенных ассетов
    /// </summary>
    public IReadOnlyCollection<string> RequestedAssets { get; }
    /// <summary>
    /// Загружает ассет по указанному пути
    /// </summary>
    /// <typeparam name="T">Тип ассета</typeparam>
    /// <param name="path">Путь к ассету</param>
    /// <param name="asset">Ассет для загрузки</param>
    public void LoadAsset<T>(string path, T asset);
    /// <summary>
    /// Запрашивает ассет по указанному пути
    /// </summary>
    /// <typeparam name="T">Тип ассета</typeparam>
    /// <param name="path">Путь к ассету</param>
    /// <param name="callback">Обратный вызов при загрузке ассета</param>
    public void RequestAsset<T>(string path, Action<T> callback);
    /// <summary>
    /// Обновляет менеджер ассетов (обработка очереди запросов)
    /// </summary>
    public void Update() {}
    /// <summary>
    /// Очищает кэш ассетов
    /// </summary>
    public void Clear();
    /// <summary>
    /// Ожидает завершения всех запросов ассетов
    /// </summary>
    public void WaitRequests();
    /// <summary>
    /// Ожидает завершения всех запросов ассетов с таймаутом
    /// </summary>
    /// <param name="timeout">Время ожидания</param>
    /// <returns>Возвращает true, если все запросы завершены до истечения таймаута, иначе false</returns>
    public bool WaitRequests(TimeSpan timeout);
    /// <summary>
    /// Создает дамп исключений в StringBuilder
    /// </summary>
    /// <param name="builder">StringBuilder для записи дампа исключений</param>
    public void CreateExceptionDump(StringBuilder builder);
}