using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the CopyDbClusterParameterGroup operation.
/// </summary>
public sealed record CopyDbClusterParameterGroupRequest
{
    public required ActionCopyDbClusterParameterGroupRequest Body { get; init; }
}
