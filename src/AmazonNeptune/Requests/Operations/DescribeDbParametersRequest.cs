using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the DescribeDbParameters operation.
/// </summary>
public sealed record DescribeDbParametersRequest
{
    public required ActionDescribeDbParametersRequest Body { get; init; }
}
