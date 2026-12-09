using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the FailoverGlobalCluster operation.
/// </summary>
public sealed record FailoverGlobalClusterRequest
{
    public required ActionFailoverGlobalClusterRequest Body { get; init; }
}
