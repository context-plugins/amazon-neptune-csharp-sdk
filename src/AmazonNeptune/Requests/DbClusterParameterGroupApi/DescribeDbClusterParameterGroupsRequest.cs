using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.DbClusterParameterGroupApi;

/// <summary>
/// The inputs of the DescribeDbClusterParameterGroups operation.
/// </summary>
public sealed record DescribeDbClusterParameterGroupsRequest
{
    public required ActionDescribeDbClusterParameterGroupsRequest Body { get; init; }
}
