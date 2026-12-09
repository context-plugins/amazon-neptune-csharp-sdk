using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the PromoteReadReplicaDbCluster operation.
/// </summary>
public sealed record PromoteReadReplicaDbClusterRequest
{
    public required ActionPromoteReadReplicaDbClusterRequest Body { get; init; }
}
