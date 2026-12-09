using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

/// <summary>
/// The openCypher explain mode. Can be one of: static, dynamic, or details.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExplainMode>))]
public sealed class ExplainMode : OpenStringEnum<ExplainMode>
{
    private ExplainMode(string value) : base(value)
    {
    }

    public static readonly ExplainMode Static = new("static");

    public static readonly ExplainMode Dynamic = new("dynamic");

    public static readonly ExplainMode Details = new("details");

    public TResult Match<TResult>(Func<TResult> onStatic,
        Func<TResult> onDynamic,
        Func<TResult> onDetails,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Static => onStatic(),
            _ when this == Dynamic => onDynamic(),
            _ when this == Details => onDetails(),
            _ => otherwise(Value)
        };

    public void Match(Action onStatic, Action onDynamic, Action onDetails, Action<string> otherwise)
    {
        if (this == Static) onStatic();
        else if (this == Dynamic) onDynamic();
        else if (this == Details) onDetails();
        else otherwise(Value);
    }
}
