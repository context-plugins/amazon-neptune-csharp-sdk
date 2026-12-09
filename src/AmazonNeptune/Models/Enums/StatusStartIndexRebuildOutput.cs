using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

/// <summary>
/// The current status of the rebuild operation. See RebuildStatus for possible values.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusStartIndexRebuildOutput>))]
public sealed class StatusStartIndexRebuildOutput : OpenStringEnum<StatusStartIndexRebuildOutput>
{
    private StatusStartIndexRebuildOutput(string value) : base(value)
    {
    }

    public static readonly StatusStartIndexRebuildOutput Preparing = new("PREPARING");

    public static readonly StatusStartIndexRebuildOutput Rebuilding = new("REBUILDING");

    public static readonly StatusStartIndexRebuildOutput Completed = new("COMPLETED");

    public static readonly StatusStartIndexRebuildOutput Failed = new("FAILED");

    public static readonly StatusStartIndexRebuildOutput Cancelled = new("CANCELLED");

    public static readonly StatusStartIndexRebuildOutput Cancelling = new("CANCELLING");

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
