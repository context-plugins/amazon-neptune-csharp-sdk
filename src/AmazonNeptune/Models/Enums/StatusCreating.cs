using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

/// <summary>
/// The status of the graph.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCreating>))]
public sealed class StatusCreating : OpenStringEnum<StatusCreating>
{
    private StatusCreating(string value) : base(value)
    {
    }

    public static readonly StatusCreating Creating = new("CREATING");

    public static readonly StatusCreating Available = new("AVAILABLE");

    public static readonly StatusCreating Deleting = new("DELETING");

    public static readonly StatusCreating Resetting = new("RESETTING");

    public static readonly StatusCreating Updating = new("UPDATING");

    public static readonly StatusCreating Snapshotting = new("SNAPSHOTTING");

    public static readonly StatusCreating Failed = new("FAILED");

    public static readonly StatusCreating Importing = new("IMPORTING");

    public static readonly StatusCreating Starting = new("STARTING");

    public static readonly StatusCreating Stopping = new("STOPPING");

    public static readonly StatusCreating Stopped = new("STOPPED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<TResult> onResetting,
        Func<TResult> onUpdating,
        Func<TResult> onSnapshotting,
        Func<TResult> onFailed,
        Func<TResult> onImporting,
        Func<TResult> onStarting,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ when this == Resetting => onResetting(),
            _ when this == Updating => onUpdating(),
            _ when this == Snapshotting => onSnapshotting(),
            _ when this == Failed => onFailed(),
            _ when this == Importing => onImporting(),
            _ when this == Starting => onStarting(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onAvailable,
        Action onDeleting,
        Action onResetting,
        Action onUpdating,
        Action onSnapshotting,
        Action onFailed,
        Action onImporting,
        Action onStarting,
        Action onStopping,
        Action onStopped,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else if (this == Resetting) onResetting();
        else if (this == Updating) onUpdating();
        else if (this == Snapshotting) onSnapshotting();
        else if (this == Failed) onFailed();
        else if (this == Importing) onImporting();
        else if (this == Starting) onStarting();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
