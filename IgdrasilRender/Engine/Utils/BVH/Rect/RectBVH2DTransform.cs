using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Boxes;

namespace IgdrasilEngine.Engine.Utils.BVH.Rect;

/// <summary>
/// Абстрактный базовый класс для 2D трансформируемых объектов, которые могут быть добавлены в BVH структуру.
/// Представляет объект с 2D ограничивающим прямоугольником (AABB) для пространственных запросов.
/// </summary>
/// <typeparam name="T">Конкретный тип, наследующий этот класс (используется для самоотнесения)</typeparam>
public abstract class RectBVH2DTransform<T> : Component where T : RectBVH2DTransform<T>
{
    /// <summary>
    /// Получает или устанавливает 2D ограничивающий прямоугольник (AABB) объекта.
    /// Это значение должно обновляться при изменении позиции или размера объекта.
    /// </summary>
    public abstract FBox2 AABB { get; protected set; }
    
    /// <summary>
    /// Внутреннее поле, хранящее ссылку на узел листа BVH дерева, в котором находится этот объект.
    /// Используется для быстрых локальных запросов (назад вверх по дереву).
    /// Поле устанавливается внутренним образом BVH структурой.
    /// </summary>
    public RectBVH2D<T>.Leaf? Location { get; protected internal set; }

    /// <summary>
    /// Находит все объекты в пределах заданного радиуса от центра этого объекта и добавляет результаты в список.
    /// Поиск выполняется эффективно, начиная с текущего расположения в BVH дереве.
    /// </summary>
    /// <param name="radius">Радиус поиска</param>
    /// <param name="result">Список для добавления найденных объектов</param>
    public void FindNearest(float radius, List<T> result)
    {
        Location?.FindNearestBwd(AABB.Center, radius, result);
    }
    
    /// <summary>
    /// Находит все объекты, которые пересекаются с ограничивающим прямоугольником этого объекта, и добавляет результаты в список.
    /// Поиск выполняется эффективно, начиная с текущего расположения в BVH дереве.
    /// </summary>
    /// <param name="result">Список для добавления найденных объектов</param>
    public void Collisions(List<T> result)
    {
        Location?.CollisionsBwd(AABB, result);
    }

    /// <summary>
    /// Находит все объекты в пределах заданного радиуса от центра этого объекта и возвращает новый список результатов.
    /// </summary>
    /// <param name="radius">Радиус поиска</param>
    /// <returns>Новый список найденных объектов</returns>
    public List<T> FindNearest(float radius)
    {
        var result = new List<T>();
        FindNearest(radius, result);
        return result;
    }
}