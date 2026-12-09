using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Mode>))]
public sealed class Mode : OpenStringEnum<Mode>
{
    private Mode(string value) : base(value)
    {
    }

    public static readonly Mode Basic = new("BASIC");

    public static readonly Mode Detailed = new("DETAILED");

    public TResult Match<TResult>(Func<TResult> onBasic, Func<TResult> onDetailed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Basic => onBasic(),
            _ when this == Detailed => onDetailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onBasic, Action onDetailed, Action<string> otherwise)
    {
        if (this == Basic) onBasic();
        else if (this == Detailed) onDetailed();
        else otherwise(Value);
    }
}
