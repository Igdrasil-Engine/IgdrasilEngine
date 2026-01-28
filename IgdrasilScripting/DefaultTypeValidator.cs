namespace IgdrasilEngine.Engine.Scripting;

/// <summary>
/// Реализация валидатора типов по умолчанию
/// </summary>
public class DefaultTypeValidator : ITypeValidator
{
    private static readonly HashSet<Type> SupportedTypes = new()
    {
        typeof(void),
        typeof(bool),
        typeof(byte), typeof(sbyte),
        typeof(short), typeof(ushort),
        typeof(int), typeof(uint),
        typeof(long), typeof(ulong),
        typeof(float), typeof(double), typeof(decimal),
        typeof(char), typeof(string),
        typeof(object)
    };

    public TypeValidationResult ValidateType(Type type)
    {
        if (type == null)
            return TypeValidationResult.Failure("Type cannot be null");

        if (type.IsGenericTypeDefinition)
            return TypeValidationResult.Failure("Open generic types are not supported");

        if (type.ContainsGenericParameters)
            return TypeValidationResult.Failure("Types with generic parameters are not supported");

        var warnings = new List<string>();
        if (type.IsAbstract && !type.IsInterface)
            warnings.Add("Abstract types may have limited functionality in scripts");

        return TypeValidationResult.Success(warnings);
    }

    public TypeValidationResult ValidateMethod(Delegate method)
    {
        if (method == null)
            return TypeValidationResult.Failure("Method cannot be null");

        var parameters = ValidateFunctionParameters(method);
        if (!parameters.IsValid)
            return parameters;

        return ValidateReturnType(method.Method.ReturnType);
    }

    public TypeValidationResult ValidateFunctionParameters(Delegate function)
    {
        if (function == null)
            return TypeValidationResult.Failure("Function cannot be null");

        var parameters = function.Method.GetParameters();
        foreach (var param in parameters)
        {
            if (!IsSupportedType(param.ParameterType))
            {
                return TypeValidationResult.Failure(
                    $"Parameter '{param.Name}' has unsupported type '{param.ParameterType.Name}'");
            }
        }

        return TypeValidationResult.Success();
    }

    public TypeValidationResult ValidateReturnType(Type returnType)
    {
        if (returnType == typeof(void))
            return TypeValidationResult.Success();

        if (!IsSupportedType(returnType))
        {
            return TypeValidationResult.Failure(
                $"Return type '{returnType.Name}' is not supported in scripts");
        }

        return TypeValidationResult.Success();
    }

    private static bool IsSupportedType(Type type)
    {
        if (SupportedTypes.Contains(type))
            return true;

        if (type.IsEnum)
            return true;

        if (type.IsArray)
            return IsSupportedType(type.GetElementType()!);

        if (type.IsGenericType)
        {
            var genericDef = type.GetGenericTypeDefinition();
            if (genericDef == typeof(List<>) || genericDef == typeof(Dictionary<,>) ||
                genericDef == typeof(Nullable<>))
            {
                return type.GetGenericArguments().All(IsSupportedType);
            }
        }

        return false;
    }
}
