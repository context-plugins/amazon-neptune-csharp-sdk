using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

/// <summary>
/// The current status of the export task. The status is CANCELLING when the export task is cancelled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Initializing = new("INITIALIZING");

    public static readonly Status Exporting = new("EXPORTING");

    public static readonly Status Succeeded = new("SUCCEEDED");

    public static readonly Status Failed = new("FAILED");

    public static readonly Status Cancelling = new("CANCELLING");

    public static readonly Status Cancelled = new("CANCELLED");

    public static readonly Status Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onInitializing,
        Func<TResult> onExporting,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onCancelling,
        Func<TResult> onCancelled,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initializing => onInitializing(),
            _ when this == Exporting => onExporting(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelling => onCancelling(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitializing,
        Action onExporting,
        Action onSucceeded,
        Action onFailed,
        Action onCancelling,
        Action onCancelled,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Initializing) onInitializing();
        else if (this == Exporting) onExporting();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == Cancelling) onCancelling();
        else if (this == Cancelled) onCancelled();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
