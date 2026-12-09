using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

/// <summary>
/// The WriteBufferSize applied to this rebuild. See the WriteBufferSize enum for possible values.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WriteBufferSizeStartIndexRebuildOutput>))]
public sealed class WriteBufferSizeStartIndexRebuildOutput : OpenStringEnum<WriteBufferSizeStartIndexRebuildOutput>
{
    private WriteBufferSizeStartIndexRebuildOutput(string value) : base(value)
    {
    }

    public static readonly WriteBufferSizeStartIndexRebuildOutput Low = new("LOW");

    public static readonly WriteBufferSizeStartIndexRebuildOutput Medium = new("MEDIUM");

    public static readonly WriteBufferSizeStartIndexRebuildOutput High = new("HIGH");

    public TResult Match<TResult>(Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onLow, Action onMedium, Action onHigh, Action<string> otherwise)
    {
        if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else otherwise(Value);
    }
}
