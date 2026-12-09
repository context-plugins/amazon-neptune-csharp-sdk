using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record ActionDeleteEventSubscriptionRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DeleteEventSubscription";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2014-10-31";

    /// <summary>
    /// The name of the event notification subscription you want to delete.
    /// </summary>
    [JsonPropertyName("SubscriptionName")]
    public required string SubscriptionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
