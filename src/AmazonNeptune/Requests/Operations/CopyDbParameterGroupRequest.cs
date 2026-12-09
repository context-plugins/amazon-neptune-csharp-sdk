using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the CopyDbParameterGroup operation.
/// </summary>
public sealed record CopyDbParameterGroupRequest
{
    public required ActionCopyDbParameterGroupRequest Body { get; init; }
}
