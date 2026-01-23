namespace IgdrasilEngine.Engine.Attributes;
/// <summary>
/// Ограничение количества экземпляров класса или интерфейса которые могут быть использованны внутри объекта.
/// Критерий используется в нескольких механизмах валидации, например для избежания нескольких трансформаций на одной сущности. 
/// </summary>
/// <param name="count">Максимальное количество экземпляров</param>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface)]
public class LimitCountAttribute(int count = 1) : Attribute
{
    /// <summary>
    /// Максимальное количество экземпляров
    /// </summary>
    public int Count { get; } = count;
}