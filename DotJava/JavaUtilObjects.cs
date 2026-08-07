namespace DotJava;

public static class JavaUtilObjects
{
    public static object requireNonNull(object value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value;
    }
}
