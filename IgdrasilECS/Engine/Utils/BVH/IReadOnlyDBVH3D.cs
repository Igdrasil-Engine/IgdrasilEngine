
using IgdrasilEngine.Engine.Mathematics.Boxes;

using IgdrasilEngine.Engine.Mathematics.Lines;

using IgdrasilEngine.Engine.Mathematics.Vectors;


namespace IgdrasilEngine.Engine.Utils.BVH;




/// <summary>
/// Интерфейс доступа только для чтения к 3D иерархическому объёму ограничения (BVH) с поддержкой прямоугольников.
/// Предоставляет методы для поиска объектов, пространственных запросов и визуализации.
/// </summary>
/// <typeparam name="T">Тип трансформируемого элемента, который должен наследоваться от <see cref="DBVH3DTransform{T}"/></typeparam>
public interface IReadOnlyDBVH3D<T> where T : DBVH3DTransform<T>
{
    /// <summary>
    /// Возвращает глубину BVH дерева (количество уровней).
    /// </summary>
    /// <returns>Глубина дерева</returns>
    public uint Depth();
    
    /// <summary>
    /// Находит все объекты в пределах заданного радиуса от позиции и возвращает новый список результатов.
    /// </summary>
    /// <param name="position">3D позиция для поиска</param>
    /// <param name="radius">Радиус поиска</param>
    /// <returns>Новый список найденных объектов</returns>
    public List<T> FindNearest(DVector3 position, double radius);
    
    /// <summary>
    /// Находит все объекты в пределах заданного радиуса от позиции и добавляет результаты в существующий список.
    /// </summary>
    /// <param name="position">3D позиция для поиска</param>
    /// <param name="radius">Радиус поиска</param>
    /// <param name="result">Список для добавления найденных объектов</param>
    public void FindNearest(DVector3 position, double radius, List<T> result);
  
    /// <summary>
    /// Получает граничный прямоугольник, охватывающий все объекты в BVH.
    /// </summary>
    /// <returns>3D прямоугольник, охватывающий всё содержимое BVH</returns>
    public DBox3 GetBoundaryBox();
    
    /// <summary>
    /// Выполняет трассировку луча и находит все объекты, пересекаемые лучом.
    /// </summary>
    /// <param name="ray">3D луч для трассировки</param>
    /// <param name="result">Список для добавления найденных объектов</param>
    public void Raycast(DRay3 ray, List<T> result);
    
    /// <summary>
    /// Выполняет трассировку линии и находит все объекты, пересекаемые линией.
    /// </summary>
    /// <param name="line">3D линия для трассировки</param>
    /// <param name="result">Список для добавления найденных объектов</param>
    public void Linecast(DLine3 line, List<T> result);
    
    /// <summary>
    /// Находит все объекты, которые пересекаются с заданным прямоугольником, и добавляет результаты в список.
    /// </summary>
    /// <param name="aabb">3D прямоугольник для проверки столкновения</param>
    /// <param name="result">Список для добавления найденных объектов</param>
    public void Collisions(DBox3 aabb, List<T> result);
    
    /// <summary>
    /// Находит все объекты, которые пересекаются с заданным прямоугольником, и возвращает новый список.
    /// </summary>
    /// <param name="aabb">3D прямоугольник для проверки столкновения</param>
    /// <returns>Новый список найденных объектов</returns>
    public List<T> Collisions(DBox3 aabb);
}