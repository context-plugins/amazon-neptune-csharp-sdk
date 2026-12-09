using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.DbClusterEndpointApi;

/// <summary>
/// The inputs of the DescribeDbClusterEndpoints operation.
/// </summary>
public sealed record DescribeDbClusterEndpointsRequest
{
    public required ActionDescribeDbClusterEndpointsRequest Body { get; init; }
}
