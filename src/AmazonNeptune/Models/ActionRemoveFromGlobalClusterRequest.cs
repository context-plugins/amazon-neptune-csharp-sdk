using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record ActionRemoveFromGlobalClusterRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "RemoveFromGlobalCluster";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2014-10-31";

    /// <summary>
    /// The identifier of the Neptune global database from which to detach the specified Neptune DB cluster.
    /// </summary>
    [JsonPropertyName("GlobalClusterIdentifier")]
    public required string GlobalClusterIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) identifying the cluster to be detached from the Neptune global database cluster.
    /// </summary>
    [JsonPropertyName("DbClusterIdentifier")]
    public required string DbClusterIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
