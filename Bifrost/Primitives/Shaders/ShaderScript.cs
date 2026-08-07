using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Bifrost.Enums;

namespace IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

/// <summary>
/// Структура для хранения шейдерного скрипта и его типа
/// </summary>
public struct ShaderScript : IEquatable<ShaderScript>
{
    /// <summary>
    /// Тип шейдера
    /// </summary>
    [SerializableField] public ShaderType Type { get; private set; }
    /// <summary>
    /// Код шейдера
    /// </summary>
    [SerializableField] public string Code { get; private set; }
    /// <summary>
    /// Создает шейдерный скрипт
    /// </summary>
    /// <param name="type">Тип шейдера</param>
    /// <param name="code">Код шейдера</param>
    public ShaderScript(ShaderType type, string code)
    {
        Type = type;
        Code = code;
    }
    /// <summary>
    /// Деконструктор шейдерного скрипта
    /// </summary>
    /// <param name="type">Тип шейдера</param>
    /// <param name="code">Код шейдера</param>
    public readonly void Deconstruct(out ShaderType type, out string code)
    {
        type = Type;
        code = Code;
    }
    /// <summary>
    /// Проверяет равенство с другим шейдерным скриптом
    /// </summary>
    /// <param name="other">Другой шейдерный скрипт</param>
    /// <returns>Возвращает true, если шейдерные скрипты равны, иначе false</returns>
    public readonly bool Equals(ShaderScript other) => 
        Type == other.Type && Code == other.Code;
    /// <summary>
    /// Проверяет равенство с другим объектом
    /// </summary>
    /// <param name="obj">Другой объект</param>
    /// <returns>Возвращает true, если объекты равны, иначе false</returns>
    public override readonly bool Equals(object? obj) => 
        obj is ShaderScript other && Equals(other);
    /// <summary>
    /// Возвращает хеш-код шейдерного скрипта
    /// </summary>
    /// <returns>Хеш-код шейдерного скрипта</returns>
    public override readonly int GetHashCode() => HashCode.Combine((int)Type, Code);

    /// <summary>
    /// Переопределение оператора равенства
    /// </summary>
    /// <param name="left">Левый шейдерный скрипт</param>
    /// <param name="right">Правый шейдерный скрипт</param>
    /// <returns>Возвращает true, если шейдерные скрипты равны, иначе false</returns>
    public static bool operator ==(ShaderScript left, ShaderScript right) => left.Equals(right);
    /// <summary>
    /// Переопределение оператора неравенства
    /// </summary>
    /// <param name="left">Левый шейдерный скрипт</param>
    /// <param name="right">Правый шейдерный скрипт</param>
    /// <returns>Возвращает true, если шейдерные скрипты не равны, иначе false</returns>
    public static bool operator !=(ShaderScript left, ShaderScript right) => !(left == right);
}