using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the ModifyDbSubnetGroup operation.
/// </summary>
public sealed record ModifyDbSubnetGroupRequest
{
    public required ActionModifyDbSubnetGroupRequest Body { get; init; }
}
