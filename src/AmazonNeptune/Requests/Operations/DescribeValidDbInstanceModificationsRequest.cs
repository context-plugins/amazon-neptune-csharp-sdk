using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the DescribeValidDbInstanceModifications operation.
/// </summary>
public sealed record DescribeValidDbInstanceModificationsRequest
{
    public required ActionDescribeValidDbInstanceModificationsRequest Body { get; init; }
}
