namespace IgdrasilEngine.Engine
{
    /// <summary>
    /// Базовый класс для всех игровых объектов в движке
    /// </summary>
    public class GameObject
    {
        /// <summary>
        /// Уникальный идентификатор объекта
        /// </summary>
        public Guid GUID { get; set; }

        /// <summary>
        /// Создает новый игровой объект с уникальным GUID
        /// </summary>
        public GameObject() => GUID = GUID = Guid.NewGuid();
        /// <summary>
        /// Создает игровой объект с заданным GUID
        /// </summary>
        /// <param name="GUID">Уникальный идентификатор объекта</param>
        public GameObject(Guid GUID) => this.GUID = GUID;

        /// <summary>
        /// Сравнивает два игровых объекта по их GUID
        /// </summary>
        /// <param name="other">Другой игровой объект для сравнения</param>
        /// <returns>True, если GUID совпадают, иначе False</returns>
        protected bool Equals(GameObject other) => GUID.Equals(other.GUID);

        /// <summary>
        /// Переопределение метода Equals для сравнения игровых объектов
        /// </summary>
        /// <param name="obj">Объект для сравнения</param>
        /// <returns>True, если объекты равны, иначе False</returns>
        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            return obj.GetType() == GetType() && Equals((GameObject)obj);
        }
        /// <summary>
        /// Переопределение метода GetHashCode для получения хэш-кода на основе GUID
        /// </summary>
        /// <returns>Хэш-код объекта</returns>
        public override int GetHashCode() => GUID.GetHashCode();
        /// <summary>
        /// Переопределение метода ToString для представления объекта в виде строки
        /// </summary>
        /// <returns>Строковое представление объекта</returns>
        public override string ToString() => $"{{{GetType().Name} {GUID}}}";
        /// <summary>
        /// Переопределение оператора равенства для игровых объектов
        /// </summary>
        /// <param name="left">Первый игровой объект для сравнения</param>
        /// <param name="right">Второй игровой объект для сравнения</param>
        /// <returns>True, если объекты равны, иначе False</returns>
        public static bool operator ==(GameObject? left, GameObject? right) => Equals(left, right);
        /// <summary>
        /// Переопределение оператора неравенства для игровых объектов
        /// </summary>
        /// <param name="left">Первый игровой объект для сравнения</param>
        /// <param name="right">Второй игровой объект для сравнения</param>
        /// <returns>True, если объекты не равны, иначе False</returns>
        public static bool operator !=(GameObject? left, GameObject? right) => !(left == right);
    }
}