using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Math.Noises.Linear
{
    /// <summary>
    /// 3D Curl Noise на основе Perlin шума
    /// </summary>
    public class CurlNoise3D : INoise<FVector3, FVector3>
    {
        /// <summary>
        /// Первый градиентный шум для генерации Curl Noise
        /// </summary>
        [SerializableField, ShowInInspector] private readonly GradientNoise3D _noise1;
        /// <summary>
        /// Второй градиентный шум для генерации Curl Noise
        /// </summary>
        [SerializableField, ShowInInspector] private readonly GradientNoise3D _noise2;
        /// <summary>
        /// Конструктор CurlNoise3D с указанными градиентными шумами
        /// </summary>
        /// <param name="noise1">Первый градиентный шум</param>
        /// <param name="noise2">Второй градиентный шум</param>
        public CurlNoise3D(GradientNoise3D noise1, GradientNoise3D noise2)
        {
            _noise1 = noise1;
            _noise2 = noise2;
        }
        /// <summary>
        /// Конструктор CurlNoise3D с указанным сидом
        /// </summary>
        /// <param name="seed">Сид для генерации шума</param>
        public CurlNoise3D(ulong seed)
        {
            var random = new Random(seed);
            _noise1 = new GradientNoise3D(random.NextULong());
            _noise2 = new GradientNoise3D(random.NextULong());
        }
        /// <summary>
        /// Генерирует Curl Noise для заданной 3D точки
        /// </summary>
        /// <param name="value">3D точка для генерации шума</param>
        /// <returns>Вектор Curl Noise в заданной точке</returns>
        public FVector3 Generate(FVector3 value) => FVector3.Cross(_noise1.Generate(value), _noise2.Generate(value));
    }
}