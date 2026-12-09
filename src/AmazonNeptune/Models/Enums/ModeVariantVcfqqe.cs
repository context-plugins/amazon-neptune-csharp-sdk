using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ModeVariantVcfqqe>))]
public sealed class ModeVariantVcfqqe : OpenStringEnum<ModeVariantVcfqqe>
{
    private ModeVariantVcfqqe(string value) : base(value)
    {
    }

    public static readonly ModeVariantVcfqqe Basic = new("basic");

    public static readonly ModeVariantVcfqqe Detailed = new("detailed");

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
