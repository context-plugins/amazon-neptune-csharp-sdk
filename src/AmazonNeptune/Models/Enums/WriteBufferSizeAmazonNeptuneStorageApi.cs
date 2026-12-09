using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

/// <summary>
/// The WriteBufferSize in effect for this rebuild, as echoed from the original StartIndexRebuild request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WriteBufferSizeAmazonNeptuneStorageApi>))]
public sealed class WriteBufferSizeAmazonNeptuneStorageApi : OpenStringEnum<WriteBufferSizeAmazonNeptuneStorageApi>
{
    private WriteBufferSizeAmazonNeptuneStorageApi(string value) : base(value)
    {
    }

    public static readonly WriteBufferSizeAmazonNeptuneStorageApi Low = new("LOW");

    public static readonly WriteBufferSizeAmazonNeptuneStorageApi Medium = new("MEDIUM");

    public static readonly WriteBufferSizeAmazonNeptuneStorageApi High = new("HIGH");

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
