using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.DbClusterEndpointApi;

/// <summary>
/// The inputs of the DeleteDbClusterEndpoint operation.
/// </summary>
public sealed record DeleteDbClusterEndpointRequest
{
    public required ActionDeleteDbClusterEndpointRequest Body { get; init; }
}
