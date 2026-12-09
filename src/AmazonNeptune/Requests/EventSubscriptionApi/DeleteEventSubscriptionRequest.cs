using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.EventSubscriptionApi;

/// <summary>
/// The inputs of the DeleteEventSubscription operation.
/// </summary>
public sealed record DeleteEventSubscriptionRequest
{
    public required ActionDeleteEventSubscriptionRequest Body { get; init; }
}
