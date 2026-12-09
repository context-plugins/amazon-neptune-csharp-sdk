using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.EventSubscriptionApi;

/// <summary>
/// The inputs of the ModifyEventSubscription operation.
/// </summary>
public sealed record ModifyEventSubscriptionRequest
{
    public required ActionModifyEventSubscriptionRequest Body { get; init; }
}
