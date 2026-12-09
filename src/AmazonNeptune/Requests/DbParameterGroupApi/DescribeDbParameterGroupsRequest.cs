using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.DbParameterGroupApi;

/// <summary>
/// The inputs of the DescribeDbParameterGroups operation.
/// </summary>
public sealed record DescribeDbParameterGroupsRequest
{
    public required ActionDescribeDbParameterGroupsRequest Body { get; init; }
}
