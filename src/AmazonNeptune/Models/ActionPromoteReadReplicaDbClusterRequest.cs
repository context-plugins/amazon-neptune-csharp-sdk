using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record ActionPromoteReadReplicaDbClusterRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "PromoteReadReplicaDBCluster";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2014-10-31";

    /// <summary>
    /// Not supported.
    /// </summary>
    [JsonPropertyName("DBClusterIdentifier")]
    public required string DbClusterIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
