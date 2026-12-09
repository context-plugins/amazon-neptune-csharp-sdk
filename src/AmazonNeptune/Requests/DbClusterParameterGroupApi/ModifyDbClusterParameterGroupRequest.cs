using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.DbClusterParameterGroupApi;

/// <summary>
/// The inputs of the ModifyDbClusterParameterGroup operation.
/// </summary>
public sealed record ModifyDbClusterParameterGroupRequest
{
    public required ActionModifyDbClusterParameterGroupRequest Body { get; init; }
}
