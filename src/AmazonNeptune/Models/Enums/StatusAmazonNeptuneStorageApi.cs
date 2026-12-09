using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

/// <summary>
/// The current status of the rebuild operation. See RebuildStatus for possible values: PREPARING, REBUILDING, COMPLETED, FAILED, CANCELLING or CANCELLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonNeptuneStorageApi>))]
public sealed class StatusAmazonNeptuneStorageApi : OpenStringEnum<StatusAmazonNeptuneStorageApi>
{
    private StatusAmazonNeptuneStorageApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonNeptuneStorageApi Preparing = new("PREPARING");

    public static readonly StatusAmazonNeptuneStorageApi Rebuilding = new("REBUILDING");

    public static readonly StatusAmazonNeptuneStorageApi Completed = new("COMPLETED");

    public static readonly StatusAmazonNeptuneStorageApi Failed = new("FAILED");

    public static readonly StatusAmazonNeptuneStorageApi Cancelled = new("CANCELLED");

    public static readonly StatusAmazonNeptuneStorageApi Cancelling = new("CANCELLING");

    public TResult Match<TResult>(Func<TResult> onPreparing,
        Func<TResult> onRebuilding,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onCancelled,
        Func<TResult> onCancelling,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Preparing => onPreparing(),
            _ when this == Rebuilding => onRebuilding(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Cancelling => onCancelling(),
            _ => otherwise(Value)
        };

    public void Match(Action onPreparing,
        Action onRebuilding,
        Action onCompleted,
        Action onFailed,
        Action onCancelled,
        Action onCancelling,
        Action<string> otherwise)
    {
        if (this == Preparing) onPreparing();
        else if (this == Rebuilding) onRebuilding();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Cancelled) onCancelled();
        else if (this == Cancelling) onCancelling();
        else otherwise(Value);
    }
}
