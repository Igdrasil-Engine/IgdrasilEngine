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
            obj = Activator.CreateInstance(type, (BindingFlags)member, null, args, CultureInfo.InvariantCulture) ?? throw new ArgumentNullException();
        } catch (MissingMethodException) {
            obj = RuntimeHelpers.GetUninitializedObject(type);
        }
        return obj;
    }
    
    public static FieldInfo[] GetFields(this Type type, MemberType member) => type.GetFields((BindingFlags)member);
    public static FieldInfo[] GetFieldsAll(this Type type, MemberType member)
    {
        List<FieldInfo[]> properties =
        [
            type.GetFields(),
            type.BaseType?.GetFieldsAll(member) ?? []
        ];
        properties.AddRange(type.GetInterfaces().Select(@interface => @interface.GetFieldsAll(member)));
        return properties.SelectMany(info => info).ToArray();
    }
    public static FieldInfo? GetField(this Type type, string name, MemberType member) => type.GetField(name, (BindingFlags)member);
    
    public static PropertyInfo[] GetProperties(this Type type, MemberType member) => type.GetProperties((BindingFlags)member);

    public static PropertyInfo[] GetPropertiesAll(this Type type, MemberType member)
    {
        List<PropertyInfo[]> properties =
        [
            type.GetProperties(),
            type.BaseType?.GetPropertiesAll(member) ?? []
        ];
        properties.AddRange(type.GetInterfaces().Select(@interface => @interface.GetPropertiesAll(member)));
        return properties.SelectMany(info => info).ToArray();
    }
    public static PropertyInfo? GetProperty(this Type type, string name, MemberType member) => type.GetProperty(name, (BindingFlags)member);
    
    public static MethodInfo[] GetMethods(this Type type, MemberType member) => type.GetMethods((BindingFlags)member);
    public static MethodInfo[] GetMethodsAll(this Type type, MemberType member)
    {
        List<MethodInfo[]> properties =
        [
            type.GetMethods(),
            type.BaseType?.GetMethodsAll(member) ?? []
        ];
        properties.AddRange(type.GetInterfaces().Select(@interface => @interface.GetMethodsAll(member)));
        return properties.SelectMany(info => info).ToArray();
    }
    public static MethodInfo? GetMethod(this Type type, string name, MemberType member) => type.GetMethod(name, (BindingFlags)member);
    
    public static ConstructorInfo[] GetConstructors(this Type type, MemberType member) => type.GetConstructors((BindingFlags)member);
    public static ConstructorInfo? GetConstructor(this Type type, MemberType member, params Type[] types) => type.GetConstructor((BindingFlags)member, types);
    
    public static object GetDefaultValue(this Type type)
    {
        if (type.IsValueType)
        {
            return Activator.CreateInstance(type);
        }

        return null;
    }
}