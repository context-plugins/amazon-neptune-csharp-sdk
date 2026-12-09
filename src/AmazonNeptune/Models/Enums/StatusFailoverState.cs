using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

/// <summary>
/// The current status of the global cluster. Possible values are as follows: pending  The service received a request to switch over or fail over the global cluster. The global cluster's primary DB cluster and the specified secondary DB cluster are being verified before the operation starts. failing-over  Neptune is promoting the chosen secondary Neptune DB cluster to become the new primary DB cluster to fail over the global cluster. cancelling  The request to switch over or fail over the global cluster was cancelled and the primary Neptune DB cluster and the selected secondary Neptune DB clust
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusFailoverState>))]
public sealed class StatusFailoverState : OpenStringEnum<StatusFailoverState>
{
    private StatusFailoverState(string value) : base(value)
    {
    }

    public static readonly StatusFailoverState Pending = new("pending");

    public static readonly StatusFailoverState FailingOver = new("failing-over");

    public static readonly StatusFailoverState Cancelling = new("cancelling");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onFailingOver,
        Func<TResult> onCancelling,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == FailingOver => onFailingOver(),
            _ when this == Cancelling => onCancelling(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onFailingOver, Action onCancelling, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == FailingOver) onFailingOver();
        else if (this == Cancelling) onCancelling();
        else otherwise(Value);
    }
}
