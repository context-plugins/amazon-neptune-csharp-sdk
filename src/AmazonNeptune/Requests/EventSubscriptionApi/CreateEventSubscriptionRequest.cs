using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.EventSubscriptionApi;

/// <summary>
/// The inputs of the CreateEventSubscription operation.
/// </summary>
public sealed record CreateEventSubscriptionRequest
{
    public required ActionCreateEventSubscriptionRequest Body { get; init; }
}
