using System.Runtime.CompilerServices;

namespace IgdrasilEngine.Engine.Utils;

public static class RuntimeUtils
{
    public static object CreateInstance(this Type type, bool nonPublic = false)
    {
        object? obj;
        try {
            obj = Activator.CreateInstance(type, nonPublic) ?? throw new ArgumentNullException();
        } catch (MissingMethodException) {
            obj = RuntimeHelpers.GetUninitializedObject(type);
        }
        return obj;
    }
}