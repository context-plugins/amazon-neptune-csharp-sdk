using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the RemoveSourceIdentifierFromSubscription operation.
/// </summary>
public sealed record RemoveSourceIdentifierFromSubscriptionRequest
{
    public required ActionRemoveSourceIdentifierFromSubscriptionRequest Body { get; init; }
}
