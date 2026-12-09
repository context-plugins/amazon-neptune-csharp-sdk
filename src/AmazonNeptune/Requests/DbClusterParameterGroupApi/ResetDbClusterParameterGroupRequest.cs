using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.DbClusterParameterGroupApi;

/// <summary>
/// The inputs of the ResetDbClusterParameterGroup operation.
/// </summary>
public sealed record ResetDbClusterParameterGroupRequest
{
    public required ActionResetDbClusterParameterGroupRequest Body { get; init; }
}
