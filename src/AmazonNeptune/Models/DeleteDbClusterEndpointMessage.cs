using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record DeleteDbClusterEndpointMessage
{
    /// <summary>
    /// The identifier associated with the custom endpoint. This parameter is stored as a lowercase string.
    /// </summary>
    [JsonPropertyName("DBClusterEndpointIdentifier")]
    public required string DbClusterEndpointIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
