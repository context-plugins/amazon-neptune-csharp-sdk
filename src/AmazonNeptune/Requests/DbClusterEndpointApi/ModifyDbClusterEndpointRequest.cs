using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.DbClusterEndpointApi;

/// <summary>
/// The inputs of the ModifyDbClusterEndpoint operation.
/// </summary>
public sealed record ModifyDbClusterEndpointRequest
{
    public required ActionModifyDbClusterEndpointRequest Body { get; init; }
}
