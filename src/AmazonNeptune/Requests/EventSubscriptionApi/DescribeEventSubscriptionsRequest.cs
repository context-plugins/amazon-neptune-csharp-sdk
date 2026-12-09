using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.EventSubscriptionApi;

/// <summary>
/// The inputs of the DescribeEventSubscriptions operation.
/// </summary>
public sealed record DescribeEventSubscriptionsRequest
{
    public required ActionDescribeEventSubscriptionsRequest Body { get; init; }
}
