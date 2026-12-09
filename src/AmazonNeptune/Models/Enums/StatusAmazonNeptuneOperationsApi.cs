using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

/// <summary>
/// The status of the cancellation request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonNeptuneOperationsApi>))]
public sealed class StatusAmazonNeptuneOperationsApi : OpenStringEnum<StatusAmazonNeptuneOperationsApi>
{
    private StatusAmazonNeptuneOperationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonNeptuneOperationsApi Preparing = new("PREPARING");

    public static readonly StatusAmazonNeptuneOperationsApi Rebuilding = new("REBUILDING");

    public static readonly StatusAmazonNeptuneOperationsApi Completed = new("COMPLETED");

    public static readonly StatusAmazonNeptuneOperationsApi Failed = new("FAILED");

    public static readonly StatusAmazonNeptuneOperationsApi Cancelled = new("CANCELLED");

    public static readonly StatusAmazonNeptuneOperationsApi Cancelling = new("CANCELLING");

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
