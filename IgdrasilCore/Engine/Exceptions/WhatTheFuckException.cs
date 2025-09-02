using System.Text;

namespace IgdrasilEngine.Engine.Exceptions;

public class WhatTheFuckException : IgdrasilException
{
    private readonly string _wtfData;


    public WhatTheFuckException(string wtfData)
    {
        _wtfData = wtfData;
    }

    public WhatTheFuckException(string wtfData, string? message) : base(message)
    {
        _wtfData = wtfData;
    }

    public WhatTheFuckException(string wtfData, string? message, Exception? innerException) : base(message, innerException)
    {
        _wtfData = wtfData;
    }

    public override void WriteAdditionalData(StringBuilder builder)
    {
        builder.AppendLine("## WTF: " + _wtfData);
    }
    public override string[] AdditionalTags => [ExceptionTags.WTF];
}