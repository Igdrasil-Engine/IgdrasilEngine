using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.ECS.Events;

namespace IgdrasilEngine.Engine.Runtime.Loading;
/// <summary>
/// Компонент данных для системы загрузки ресурсов через ECS
/// </summary>
/// <typeparam name="T">Тип ресурса</typeparam>
public class ResourceLoaderData<T> : Component
{
    /// <summary>
    /// Путь к ресурсу для загрузки
    /// </summary>
    [SerializableField, ShowInInspector] public string ResourcePath { get; set; }
    /// <summary>
    /// Событие, вызываемое при успешной загрузке ресурса
    /// </summary>
    [SerializableField, ShowInInspector] public GameEvent<T> OnLoad { get; private set; } = new();
    /// <summary>
    /// Флаг, указывающий, нужно ли удалять компонент после загрузки ресурса
    /// </summary>
    [SerializableField, ShowInInspector] public bool DestroyAfterLoad { get; set; } = true;
}