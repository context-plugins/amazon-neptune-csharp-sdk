using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the DescribeEngineDefaultParameters operation.
/// </summary>
public sealed record DescribeEngineDefaultParametersRequest
{
    public required ActionDescribeEngineDefaultParametersRequest Body { get; init; }
}
