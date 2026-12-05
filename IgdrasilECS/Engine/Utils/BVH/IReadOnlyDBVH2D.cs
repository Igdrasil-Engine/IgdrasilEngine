
using IgdrasilEngine.Engine.Mathematics.Boxes;

using IgdrasilEngine.Engine.Mathematics.Lines;

using IgdrasilEngine.Engine.Mathematics.Vectors;


namespace IgdrasilEngine.Engine.Utils.BVH;




/// <summary>
/// Интерфейс доступа только для чтения к 2D иерархическому объёму ограничения (BVH) с поддержкой прямоугольников.
/// Предоставляет методы для поиска объектов, пространственных запросов и визуализации.
/// </summary>
/// <typeparam name="T">Тип трансформируемого элемента, который должен наследоваться от <see cref="DBVH2DTransform{T}"/></typeparam>
public interface IReadOnlyDBVH2D<T> where T : DBVH2DTransform<T>
{
    /// <summary>
    /// Возвращает глубину BVH дерева (количество уровней).
    /// </summary>
    /// <returns>Глубина дерева</returns>
    public uint Depth();
    
    /// <summary>
    /// Находит все объекты в пределах заданного радиуса от позиции и возвращает новый список результатов.
    /// </summary>
    /// <param name="position">2D позиция для поиска</param>
    /// <param name="radius">Радиус поиска</param>
    /// <returns>Новый список найденных объектов</returns>
    public List<T> FindNearest(DVector2 position, double radius);
    
    /// <summary>
    /// Находит все объекты в пределах заданного радиуса от позиции и добавляет результаты в существующий список.
    /// </summary>
    /// <param name="position">2D позиция для поиска</param>
    /// <param name="radius">Радиус поиска</param>
    /// <param name="result">Список для добавления найденных объектов</param>
    public void FindNearest(DVector2 position, double radius, List<T> result);
  
    /// <summary>
    /// Получает граничный прямоугольник, охватывающий все объекты в BVH.
    /// </summary>
    /// <returns>2D прямоугольник, охватывающий всё содержимое BVH</returns>
    public DBox2 GetBoundaryBox();
    
    /// <summary>
    /// Выполняет трассировку луча и находит все объекты, пересекаемые лучом.
    /// </summary>
    /// <param name="ray">2D луч для трассировки</param>
    /// <param name="result">Список для добавления найденных объектов</param>
    public void Raycast(DRay2 ray, List<T> result);
    
    /// <summary>
    /// Выполняет трассировку линии и находит все объекты, пересекаемые линией.
    /// </summary>
    /// <param name="line">2D линия для трассировки</param>
    /// <param name="result">Список для добавления найденных объектов</param>
    public void Linecast(DLine2 line, List<T> result);
    
    /// <summary>
    /// Находит все объекты, которые пересекаются с заданным прямоугольником, и добавляет результаты в список.
    /// </summary>
    /// <param name="aabb">2D прямоугольник для проверки столкновения</param>
    /// <param name="result">Список для добавления найденных объектов</param>
    public void Collisions(DBox2 aabb, List<T> result);
    
    /// <summary>
    /// Находит все объекты, которые пересекаются с заданным прямоугольником, и возвращает новый список.
    /// </summary>
    /// <param name="aabb">2D прямоугольник для проверки столкновения</param>
    /// <returns>Новый список найденных объектов</returns>
    public List<T> Collisions(DBox2 aabb);
}