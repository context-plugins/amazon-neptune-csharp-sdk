using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the DeleteDbSubnetGroup operation.
/// </summary>
public sealed record DeleteDbSubnetGroupRequest
{
    public required ActionDeleteDbSubnetGroupRequest Body { get; init; }
}
