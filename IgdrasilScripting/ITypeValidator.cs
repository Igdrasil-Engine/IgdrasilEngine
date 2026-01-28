namespace IgdrasilEngine.Engine.Scripting;

/// <summary>
/// Интерфейс для валидации типов при регистрации в скриптинговом движке
/// </summary>
public interface ITypeValidator
{
    /// <summary>
    /// Проверяет, может ли тип быть зарегистрирован в скриптинге
    /// </summary>
    /// <param name="type">Тип для проверки</param>
    /// <returns>Результат валидации</returns>
    TypeValidationResult ValidateType(Type type);
    
    /// <summary>
    /// Проверяет, может ли метод быть зарегистрирован
    /// </summary>
    /// <param name="method">Метод для проверки</param>
    /// <returns>Результат валидации</returns>
    TypeValidationResult ValidateMethod(Delegate method);
    
    /// <summary>
    /// Проверяет совместимость типов параметров функции
    /// </summary>
    /// <param name="function">Функция для проверки</param>
    /// <returns>Результат валидации</returns>
    TypeValidationResult ValidateFunctionParameters(Delegate function);
    
    /// <summary>
    /// Проверяет, совместим ли возвращаемый тип со скриптинговым движком
    /// </summary>
    /// <param name="returnType">Возвращаемый тип</param>
    /// <returns>Результат валидации</returns>
    TypeValidationResult ValidateReturnType(Type returnType);
}

/// <summary>
/// Результат валидации типа
/// </summary>
public record TypeValidationResult
{
    /// <summary>
    /// Прошла ли валидация
    /// </summary>
    public bool IsValid { get; init; }
    
    /// <summary>
    /// Сообщение об ошибке при неудачной валидации
    /// </summary>
    public string? ErrorMessage { get; init; }
    
    /// <summary>
    /// Предупреждения при успешной валидации
    /// </summary>
    public IReadOnlyList<string> Warnings { get; init; } = new List<string>();
    
    /// <summary>
    /// Рекомендации по улучшению
    /// </summary>
    public IReadOnlyList<string> Recommendations { get; init; } = new List<string>();

    /// <summary>
    /// Создает успешный результат валидации
    /// </summary>
    public static TypeValidationResult Success(IReadOnlyList<string>? warnings = null, IReadOnlyList<string>? recommendations = null)
    {
        return new TypeValidationResult
        {
            IsValid = true,
            Warnings = warnings ?? new List<string>(),
            Recommendations = recommendations ?? new List<string>()
        };
    }

    /// <summary>
    /// Создает неудачный результат валидации
    /// </summary>
    public static TypeValidationResult Failure(string errorMessage)
    {
        return new TypeValidationResult
        {
            IsValid = false,
            ErrorMessage = errorMessage
        };
    }
}
