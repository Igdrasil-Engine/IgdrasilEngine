namespace IgdrasilEngine.Engine.Utils
{
    /// <summary>
    /// Генератор псевдослучайных чисел на основе алгоритма Xoroshiro128+
    /// </summary>
    public class Random
    {
        /// <summary>
        /// Общий экземпляр генератора случайных чисел
        /// </summary>
        public static Random Shared { get; } = new();
    
    
        /// <summary>
        /// Внутреннее состояние генератора
        /// </summary>
        private ulong _state0, _state1;

        /// <summary>
        /// Инициализирует новый экземпляр генератора случайных чисел с текущим временем в качестве зерна
        /// </summary>
        public Random() : this((ulong) DateTime.Now.Ticks) {}
        /// <summary>
        /// Инициализирует новый экземпляр генератора случайных чисел с указанным зерном
        /// </summary>
        /// <param name="seed">Зерно для инициализации генератора</param>
        public Random(ulong seed)
        {
            _state0 = 4837684798579L * seed + 1209421199641L;
            _state1 = 8573465763479L * _state0 + seed;
        }
        /// <summary>
        /// Инициализирует новый экземпляр генератора случайных чисел с указанным внутренним состоянием
        /// </summary>
        /// <param name="state0">Первое значение внутреннего состояния</param>
        /// <param name="state1">Второе значение внутреннего состояния</param>
        public Random(ulong state0, ulong state1)
        {
            _state0 = state0;
            _state1 = state1;
        }
        /// <summary>
        /// Генерирует следующее случайное ulong число
        /// </summary>
        /// <returns>Случайное ulong число</returns>
        public ulong NextULong()
        {
            var s0 = _state0;
            var s1 = _state1 ^ s0;

            _state0 = (s0 << 55 | s0 >> 9) ^ s1 ^ s1 << 14;
            _state1 = s1 << 36 | s1 >> 28;

            return _state0 + _state1;
        }
        /// <summary>
        /// Генерирует следующее случайное ulong число в диапазоне [0, range)
        /// </summary>
        /// <param name="range">Верхняя граница диапазона (исключительно)</param>
        /// <returns>Случайное ulong число в указанном диапазоне</returns>
        public ulong NextULong(ulong range) => NextULong() % range;
        /// <summary>
        /// Генерирует следующее случайное ulong число в диапазоне [from, to)
        /// </summary>
        /// <param name="from">Нижняя граница диапазона (включительно)</param>
        /// <param name="to">Верхняя граница диапазона (исключительно)</param>
        /// <returns>Случайное ulong число в указанном диапазоне</returns>
        public ulong NextULong(ulong from, ulong to) => from + NextULong(to - from);

        /// <summary>
        /// Генерирует следующее случайное long число
        /// </summary>
        /// <returns>Случайное long число</returns>
        public long NextLong() => (long)NextULong();
        /// <summary>
        /// Генерирует следующее случайное long число в диапазоне [0, range)
        /// </summary>
        /// <param name="range">Верхняя граница диапазона (исключительно)</param>
        /// <returns>Случайное long число в указанном диапазоне</returns>
        public long NextLong(long range) => long.Abs(NextLong() % range);
        /// <summary>
        /// Генерирует следующее случайное long число в диапазоне [from, to)
        /// </summary>
        /// <param name="from">Нижняя граница диапазона (включительно)</param>
        /// <param name="to">Верхняя граница диапазона (исключительно)</param>
        /// <returns>Случайное long число в указанном диапазоне</returns>
        public long NextLong(long from, long to) => from + NextLong(to - from);

        /// <summary>
        /// Генерирует следующее случайное int число
        /// </summary>
        /// <returns>Случайное int число</returns>
        public int NextInt()
        {
            var value = NextULong();
            return (int)(value ^ (value >> 32));
        }
        /// <summary>
        /// Генерирует следующее случайное int число в диапазоне [0, range)
        /// </summary>
        /// <param name="range">Верхняя граница диапазона (исключительно)</param>
        /// <returns>Случайное int число в указанном диапазоне</returns>
        public int NextInt(int range) => int.Abs(NextInt() % range);
        /// <summary>
        /// Генерирует следующее случайное int число в диапазоне [from, to)
        /// </summary>
        /// <param name="from">Нижняя граница диапазона (включительно)</param>
        /// <param name="to">Верхняя граница диапазона (исключительно)</param>
        /// <returns>Случайное int число в указанном диапазоне</returns>
        public int NextInt(int from, int to) => from + NextInt(to - from);

        /// <summary>
        /// Генерирует следующее случайное uint число
        /// </summary>
        /// <returns>Случайное uint число</returns>
        public uint NextUInt()
        {
            var value = NextULong();
            return (uint)(value ^ (value >> 32));
        }
        /// <summary>
        /// Генерирует следующее случайное uint число в диапазоне [0, range)
        /// </summary>
        /// <param name="range">Верхняя граница диапазона (исключительно)</param>
        /// <returns>Случайное uint число в указанном диапазоне</returns>
        public uint NextUInt(uint range) => NextUInt() % range;
        /// <summary>
        /// Генерирует следующее случайное uint число в диапазоне [from, to)
        /// </summary>
        /// <param name="from">Нижняя граница диапазона (включительно)</param>
        /// <param name="to">Верхняя граница диапазона (исключительно)</param>
        /// <returns>Случайное uint число в указанном диапазоне</returns>
        public uint NextUInt(uint from, uint to) => from + NextUInt(to - from);

        /// <summary>
        /// Генерирует следующее случайное short число
        /// </summary>
        /// <returns>Случайное short число</returns>
        public short NextShort()
        {
            var value = NextULong();
            return (short)(value ^ (value >> 48));
        }
        /// <summary>
        /// Генерирует следующее случайное ushort число
        /// </summary>
        /// <returns>Случайное ushort число</returns>
        public ushort NextUShort()
        {
            var value = NextULong();
            return (ushort)(value ^ (value >> 48));
        }

        /// <summary>
        /// Генерирует следующее случайное sbyte число
        /// </summary>
        /// <returns>Случайное sbyte число</returns>
        public sbyte NextSByte()
        {
            var value = NextULong();
            return (sbyte)(value ^ (value >> 56));
        }
        /// <summary>
        /// Генерирует следующее случайное byte число
        /// </summary>
        /// <returns>Случайное byte число</returns>
        public byte NextByte()
        {
            var value = NextULong();
            return (byte)(value ^ (value >> 56));
        }
        /// <summary>
        /// Генерирует следующее случайное double число в диапазоне [0.0, 1.0)
        /// </summary>
        /// <returns>Случайное double число</returns>
        public double NextDouble() => (double)NextULong() / ulong.MaxValue;
        /// <summary>
        /// Генерирует следующее случайное double число в диапазоне [0.0, range)
        /// </summary>
        /// <param name="range">Верхняя граница диапазона (исключительно)</param>
        /// <returns>Случайное double число в указанном диапазоне</returns>
        public double NextDouble(double range) => NextDouble() * range;
        /// <summary>
        /// Генерирует следующее случайное double число в диапазоне [from, to)
        /// </summary>
        /// <param name="from">Нижняя граница диапазона (включительно)</param>
        /// <param name="to">Верхняя граница диапазона (исключительно)</param>
        /// <returns>Случайное double число в указанном диапазоне</returns>
        public double NextDouble(double from, double to) => from + NextDouble(to - from);
        /// <summary>
        /// Генерирует следующее случайное float число в диапазоне [0.0f, 1.0f)
        /// </summary>
        /// <returns>Случайное float число</returns>
        public float NextFloat() => (float)NextUInt() / uint.MaxValue;
        /// <summary>
        /// Генерирует следующее случайное float число в диапазоне [0.0f, range)
        /// </summary>
        /// <param name="range">Верхняя граница диапазона (исключительно)</param>
        /// <returns>Случайное float число в указанном диапазоне</returns>
        public float NextFloat(float range) => NextFloat() * range;
        /// <summary>
        /// Генерирует следующее случайное float число в диапазоне [from, to)
        /// </summary>
        /// <param name="from">Нижняя граница диапазона (включительно)</param>
        /// <param name="to">Верхняя граница диапазона (исключительно)</param>
        /// <returns>Случайное float число в указанном диапазоне</returns>
        public float NextFloat(float from, float to) => from + NextFloat(to - from);
    
        /// <summary>
        /// Генерирует следующее случайное Half число в диапазоне [0.0, 1.0)
        /// </summary>
        /// <returns>Случайное Half число</returns>
        public Half NextHalf() => (Half)NextUShort() / (Half)ushort.MaxValue;
        /// <summary>
        /// Генерирует следующее случайное Half число в диапазоне [0.0, range)
        /// </summary>
        /// <param name="range">Верхняя граница диапазона (исключительно)</param>
        /// <returns>Случайное Half число в указанном диапазоне</returns>
        public Half NextHalf(Half range) => NextHalf() * range;
        /// <summary>
        /// Генерирует следующее случайное Half число в диапазоне [from, to)
        /// </summary>
        /// <param name="from">Нижняя граница диапазона (включительно)</param>
        /// <param name="to">Верхняя граница диапазона (исключительно)</param>
        /// <returns>Случайное Half число в указанном диапазоне</returns>
        public Half NextHalf(Half from, Half to) => from + NextHalf(to - from);
        /// <summary>
        /// Генерирует следующее случайное булево значение
        /// </summary>
        /// <returns>Случайное булево значение</returns>
        public bool NextBool() => (NextULong() & 1) == 1;
    }
}