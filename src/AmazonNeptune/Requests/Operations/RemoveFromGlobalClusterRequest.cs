using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the RemoveFromGlobalCluster operation.
/// </summary>
public sealed record RemoveFromGlobalClusterRequest
{
    public required ActionRemoveFromGlobalClusterRequest Body { get; init; }
}
