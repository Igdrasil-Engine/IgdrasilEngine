using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Mathematics.Distributions
{
    /// <summary>
    /// Нормальное (гауссово) распределение
    /// </summary>
    public class NormalDistribution : IDistribution
    {
        /// <summary>
        /// Среднее значение распределения
        /// </summary>
        [SerializableField, ShowInInspector] public float Mean { get; }
        /// <summary>
        /// Стандартное отклонение распределения
        /// </summary>
        [SerializableField, ShowInInspector] public float StandardDeviation { get; } = 1;
        /// <summary>
        /// Константа распределения
        /// </summary>
        private readonly float _const;
        /// <summary>
        /// Обратная константа распределения
        /// </summary>
        private readonly float _inv;
        /// <summary>
        /// Аппроксимационная константа для обратной функции распределения
        /// </summary>
        private const float ApproxConst = 1.1785113f;
        /// <summary>
        /// Инициализирует нормальное распределение со средним 0 и стандартным отклонением 1
        /// </summary>
        private NormalDistribution()
        {
            _inv = StandardDeviation * MathF.Sqrt(MathF.PI);
            _const = 1f / _inv;
        }
        /// <summary>
        /// Инициализирует нормальное распределение с заданным средним и стандартным отклонением
        /// </summary>
        /// <param name="mean">Среднее значение распределения</param>
        /// <param name="standardDeviation">Стандартное отклонение распределения</param>
        public NormalDistribution(float mean, float standardDeviation)
        {
            Mean = mean;
            StandardDeviation = standardDeviation;
            _inv = StandardDeviation * MathF.Sqrt(MathF.PI);
            _const = 1f / _inv;
        }
        /// <summary>
        /// Вычисляет значение функции плотности вероятности в точке x
        /// </summary>
        /// <param name="x">Точка, в которой вычисляется значение функции плотности вероятности</param>
        /// <returns>Значение функции плотности вероятности в точке x</returns>
        public float Compute(float x)
        {
            var sx = (x - Mean) / StandardDeviation;
            return _const * MathF.Exp(-sx * sx);
        }
        /// <summary>
        /// Генерирует случайное значение, распределенное по нормальному закону
        /// </summary>
        /// <param name="random">Генератор случайных чисел</param>
        /// <returns>Случайное значение, распределенное по нормальному закону</returns>
        public float RandomValue(Random random) => Approx(random.NextFloat());
        /// <summary>
        /// Вычисляет обратную функцию распределения (квантильную функцию) для заданной вероятности y
        /// </summary>
        /// <param name="y">Вероятность</param>
        /// <returns>Значение обратной функции распределения для заданной вероятности y</returns>
        private float Approx(float y) => StandardDeviation * ApproxConst * MathF.Atanh(2 * y - 1) + Mean;
        /// <summary>
        /// Вычисляет точное значение обратной функции распределения для заданной вероятности y
        /// Текущая реализация неверна, используется аппроксимация
        /// </summary>
        /// <param name="y">Вероятность</param>
        /// <param name="negative">Флаг, указывающий, является ли результат отрицательным</param>
        /// <returns>Точное значение обратной функции распределения для заданной вероятности y</returns>
        private float Exact(float y, bool negative)
        {
            var value = StandardDeviation * MathF.Sqrt(-MathF.Log(y * _inv));
            return (negative ? -value : value) - Mean;
        }
    }
}