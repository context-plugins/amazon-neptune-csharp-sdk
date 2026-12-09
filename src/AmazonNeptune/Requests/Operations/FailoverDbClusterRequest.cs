using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the FailoverDbCluster operation.
/// </summary>
public sealed record FailoverDbClusterRequest
{
    public required ActionFailoverDbClusterRequest Body { get; init; }
}
