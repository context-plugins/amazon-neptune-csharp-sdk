using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

/// <summary>
/// Indicates when to apply parameter updates.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApplyMethod>))]
public sealed class ApplyMethod : OpenStringEnum<ApplyMethod>
{
    private ApplyMethod(string value) : base(value)
    {
    }

    public static readonly ApplyMethod Immediate = new("immediate");

    public static readonly ApplyMethod PendingReboot = new("pending-reboot");

    public TResult Match<TResult>(Func<TResult> onImmediate,
        Func<TResult> onPendingReboot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Immediate => onImmediate(),
            _ when this == PendingReboot => onPendingReboot(),
            _ => otherwise(Value)
        };

    public void Match(Action onImmediate, Action onPendingReboot, Action<string> otherwise)
    {
        if (this == Immediate) onImmediate();
        else if (this == PendingReboot) onPendingReboot();
        else otherwise(Value);
    }
}
