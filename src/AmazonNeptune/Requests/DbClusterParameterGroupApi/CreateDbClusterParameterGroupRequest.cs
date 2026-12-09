using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.DbClusterParameterGroupApi;

/// <summary>
/// The inputs of the CreateDbClusterParameterGroup operation.
/// </summary>
public sealed record CreateDbClusterParameterGroupRequest
{
    public required ActionCreateDbClusterParameterGroupRequest Body { get; init; }
}
