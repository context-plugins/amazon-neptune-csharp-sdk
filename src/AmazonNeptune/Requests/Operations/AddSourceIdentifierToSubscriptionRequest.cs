using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the AddSourceIdentifierToSubscription operation.
/// </summary>
public sealed record AddSourceIdentifierToSubscriptionRequest
{
    public required ActionAddSourceIdentifierToSubscriptionRequest Body { get; init; }
}
