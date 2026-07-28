using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.Mathematics.Curves
{
    /// <summary>
    /// Базовый класс для кривых
    /// </summary>
    /// <typeparam name="TOut">Тип выходного значения</typeparam>
    /// <typeparam name="TPoint">Тип точки кривой</typeparam>
    /// <typeparam name="TTime">Тип времени или параметра</typeparam>
    public abstract class Curve<TOut, TPoint, TTime>
    {
        /// <summary>
        /// Точки кривой
        /// </summary>
        [SerializableField, ShowInInspector] protected readonly List<TPoint> Points;
        /// <summary>
        /// Инициализирует новый экземпляр кривой
        /// </summary>
        protected Curve() => Points = [];
        /// <summary>
        /// Инициализирует новый экземпляр кривой с заданными точками
        /// </summary>
        /// <param name="points">Точки кривой</param>
        protected Curve(IEnumerable<TPoint> points) => Points = [.. points];

        /// <summary>
        /// Количество точек в кривой
        /// </summary>
        public int Count => Points.Count;
        /// <summary>
        /// Доступ к точке по индексу
        /// </summary>
        /// <param name="index">Индекс точки</param>
        /// <returns>Точка по заданному индексу</returns>
        public TPoint this[int index] => Points[index];
        /// <summary>
        /// Добавляет точку в кривую
        /// </summary>
        /// <param name="point">Точка для добавления</param>
        public virtual void Add(TPoint point) => Points.Add(point);
        /// <summary>
        /// Удаляет точку из кривой
        /// </summary>
        /// <param name="point">Точка для удаления</param>
        public virtual void Remove(TPoint point) => Points.Remove(point);
        /// <summary>
        /// Удаляет точку по индексу
        /// </summary>
        /// <param name="index">Индекс точки для удаления</param>
        public virtual void Remove(int index) => Points.RemoveAt(index);
        /// <summary>
        /// Вычисляет значение кривой в заданный момент времени или параметре
        /// </summary>
        /// <param name="t">Момент времени или параметр</param>
        /// <returns>Вычисленное значение кривой</returns>
        public abstract TOut Compute(TTime t);
    }
}