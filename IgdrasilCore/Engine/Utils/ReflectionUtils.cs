using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace IgdrasilEngine.Engine.Utils
{
    /// <summary>
    /// Утилиты для работы с рефлексией
    /// </summary>
    public static class ReflectionUtils
    {
        /// <summary>
        /// Создает экземпляр типа, даже если у него нет публичного конструктора
        /// </summary>
        /// <param name="type">Тип для создания экземпляра</param>
        /// <param name="nonPublic">Указывает, можно ли использовать непубличные конструкторы</param>
        /// <returns>Созданный экземпляр типа</returns>
        /// <exception cref="ArgumentNullException">Вызывается, если не удалось создать экземпляр типа</exception>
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
        /// <summary>
        /// Создает экземпляр типа с указанными аргументами конструктора, даже если у него нет публичного конструктора
        /// </summary>
        /// <param name="type">Тип для создания экземпляра</param>
        /// <param name="member">Флаги для поиска конструктора</param>
        /// <param name="args">Аргументы конструктора</param>
        /// <returns>Созданный экземпляр типа</returns>
        /// <exception cref="ArgumentNullException">Вызывается, если не удалось создать экземпляр типа</exception>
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
        /// <summary>
        /// Получает поля типа с указанными флагами поиска
        /// </summary>
        /// <param name="type">Тип для получения полей</param>
        /// <param name="member">Флаги для поиска полей</param>
        /// <returns>Массив полей типа</returns>
        public static FieldInfo[] GetFields(this Type type, MemberType member) => type.GetFields((BindingFlags)member);
        /// <summary>
        /// Получает все поля типа, включая унаследованные, с указанными флагами поиска
        /// </summary>
        /// <param name="type">Тип для получения всех полей</param>
        /// <param name="member">Флаги для поиска полей</param>
        /// <returns>Массив всех полей типа</returns>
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
        /// <summary>
        /// Получает поле типа по имени с указанными флагами поиска
        /// </summary>
        /// <param name="type">Тип для получения поля</param>
        /// <param name="name">Имя поля</param>
        /// <param name="member">Флаги для поиска поля</param>
        /// <returns>Поле типа</returns>
        public static FieldInfo? GetField(this Type type, string name, MemberType member) => type.GetField(name, (BindingFlags)member);
    
        /// <summary>
        /// Получает свойства типа с указанными флагами поиска
        /// </summary>
        /// <param name="type">Тип для получения свойств</param>
        /// <param name="member">Флаги для поиска свойств</param>
        /// <returns>Массив свойств типа</returns>
        public static PropertyInfo[] GetProperties(this Type type, MemberType member) => type.GetProperties((BindingFlags)member);
        /// <summary>
        /// Получает все свойства типа, включая унаследованные, с указанными флагами поиска
        /// </summary>
        /// <param name="type">Тип для получения всех свойств</param>
        /// <param name="member">Флаги для поиска свойств</param>
        /// <returns>Массив всех свойств типа</returns>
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
        /// <summary>
        /// Получает свойство типа по имени с указанными флагами поиска
        /// </summary>
        /// <param name="type">Тип для получения свойства</param>
        /// <param name="name">Имя свойства</param>
        /// <param name="member">Флаги для поиска свойства</param>
        /// <returns>Свойство типа</returns>
        public static PropertyInfo? GetProperty(this Type type, string name, MemberType member) => type.GetProperty(name, (BindingFlags)member);
        /// <summary>
        /// Получает методы типа с указанными флагами поиска
        /// </summary>
        /// <param name="type">Тип для получения методов</param>
        /// <param name="member">Флаги для поиска методов</param>
        /// <returns>Массив методов типа</returns>
        public static MethodInfo[] GetMethods(this Type type, MemberType member) => type.GetMethods((BindingFlags)member);
        /// <summary>
        /// Получает все методы типа, включая унаследованные, с указанными флагами поиска
        /// </summary>
        /// <param name="type">Тип для получения всех методов</param>
        /// <param name="member">Флаги для поиска методов</param>
        /// <returns>Массив всех методов типа</returns>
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
        /// <summary>
        /// Получает метод типа по имени с указанными флагами поиска
        /// </summary>
        /// <param name="type">Тип для получения метода</param>
        /// <param name="name">Имя метода</param>
        /// <param name="member">Флаги для поиска метода</param>
        /// <returns>Метод типа</returns>
        public static MethodInfo? GetMethod(this Type type, string name, MemberType member) => type.GetMethod(name, (BindingFlags)member);
        /// <summary>
        /// Получает конструкторы типа с указанными флагами поиска
        /// </summary>
        /// <param name="type">Тип для получения конструкторов</param>
        /// <param name="member">Флаги для поиска конструкторов</param>
        /// <returns>Массив конструкторов типа</returns>
        public static ConstructorInfo[] GetConstructors(this Type type, MemberType member) => type.GetConstructors((BindingFlags)member);
        /// <summary>
        /// Получает конструктор типа по типам параметров с указанными флагами поиска
        /// </summary>
        /// <param name="type">Тип для получения конструктора</param>
        /// <param name="member">Флаги для поиска конструктора</param>
        /// <param name="types">Типы параметров конструктора</param>
        /// <returns>Конструктор типа</returns>
        public static ConstructorInfo? GetConstructor(this Type type, MemberType member, params Type[] types) => type.GetConstructor((BindingFlags)member, types);
        /// <summary>
        /// Получает значение по умолчанию для типа
        /// </summary>
        /// <param name="type">Тип для получения значения по умолчанию</param>
        /// <returns>Значение по умолчанию для типа</returns>
        public static object? GetDefaultValue(this Type type) => 
            type.IsValueType ? Activator.CreateInstance(type) : null;
    }
}