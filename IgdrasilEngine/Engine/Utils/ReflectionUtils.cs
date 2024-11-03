using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace IgdrasilEngine.Engine.Utils;

public static class ReflectionUtils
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
    public static object CreateInstance(this Type type, MemberType member, params object?[]? args)
    {
        object? obj;
        try {
            obj = Activator.CreateInstance(type, Variants[(int)member], null, args, CultureInfo.InvariantCulture) ?? throw new ArgumentNullException();
        } catch (MissingMethodException) {
            obj = RuntimeHelpers.GetUninitializedObject(type);
        }
        return obj;
    }
    
    public static FieldInfo[] GetFields(this Type type, MemberType member) => type.GetFields(Variants[(int)member]);
    public static FieldInfo? GetField(this Type type, string name, MemberType member) => type.GetField(name, Variants[(int)member]);
    
    public static PropertyInfo[] GetProperties(this Type type, MemberType member) => type.GetProperties(Variants[(int)member]);
    public static PropertyInfo? GetProperty(this Type type, string name, MemberType member) => type.GetProperty(name, Variants[(int)member]);
    
    public static MethodInfo[] GetMethods(this Type type, MemberType member) => type.GetMethods(Variants[(int)member]);
    public static MethodInfo? GetMethod(this Type type, string name, MemberType member) => type.GetMethod(name, Variants[(int)member]);
    
    public static ConstructorInfo[] GetConstructors(this Type type, MemberType member) => type.GetConstructors(Variants[(int)member]);
    public static ConstructorInfo? GetConstructor(this Type type, MemberType member, params Type[] types) => type.GetConstructor(Variants[(int)member], types);


    private static readonly BindingFlags[] Variants = [
        BindingFlags.Instance | BindingFlags.Public,
        BindingFlags.Instance | BindingFlags.NonPublic,
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
        BindingFlags.Static | BindingFlags.Public,
        BindingFlags.Static | BindingFlags.NonPublic,
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
        BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public,
        BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic,
        BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic
    ];
    
    public static object GetDefaultValue(this Type type)
    {
        if (type.IsValueType)
        {
            return Activator.CreateInstance(type);
        }

        return null;
    }
}