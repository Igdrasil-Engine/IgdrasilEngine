using System.Reflection;

namespace IgdrasilEngine.Engine.Utils
{
    /// <summary>
    /// Типы членов класса для рефлексии
    /// </summary>
    public enum MemberType
    {
        PublicInstance = BindingFlags.Instance | BindingFlags.Public,
        NonPublicInstance = BindingFlags.Instance | BindingFlags.NonPublic,
        AllInstance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
        
        PublicStatic = BindingFlags.Static | BindingFlags.Public,
        NonPublicStatic = BindingFlags.Static | BindingFlags.NonPublic,
        AllStatic = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
        
        Public = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public,
        NonPublic = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic,
        All = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
    }
}