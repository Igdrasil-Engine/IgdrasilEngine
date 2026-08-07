namespace IgdrasilEngine.Engine.Exceptions
{
    /// <summary>
    /// Теги для классификации исключений
    /// </summary>
    public static class ExceptionTags
    {
        /// <summary>
        /// Тег для исключений, связанных с вводом-выводом (IO)
        /// </summary>
        public const string IO = "IO";
        /// <summary>
        /// Тег для исключений, связанных с AssetBundle
        /// </summary>
        public const string AssetBundle = "Asset Bundle";
        /// <summary>
        /// Тег для исключений, существование которых вызывает недоумение и ступор (WTF - What The Fuck)
        /// </summary>
        public const string WTF = "WTF";
        /// <summary>
        /// Тег для исключений, связанных с рендерингом
        /// </summary>
        public const string Render =  "Render";
        /// <summary>
        /// Тег для исключений, связанных с ассетами
        /// </summary>
        public const string Assets = "Assets";
    }
}