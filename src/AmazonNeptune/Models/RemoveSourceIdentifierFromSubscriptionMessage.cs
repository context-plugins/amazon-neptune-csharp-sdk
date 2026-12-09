using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record RemoveSourceIdentifierFromSubscriptionMessage
{
    /// <summary>
    /// The name of the event notification subscription you want to remove a source identifier from.
    /// </summary>
    [JsonPropertyName("SubscriptionName")]
    public required string SubscriptionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The source identifier to be removed from the subscription, such as the DB instance identifier for a DB instance or the name of a security group.
    /// </summary>
    [JsonPropertyName("SourceIdentifier")]
    public required string SourceIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
