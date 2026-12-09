using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.DbClusterEndpointApi;

/// <summary>
/// The inputs of the CreateDbClusterEndpoint operation.
/// </summary>
public sealed record CreateDbClusterEndpointRequest
{
    public required ActionCreateDbClusterEndpointRequest Body { get; init; }
}
