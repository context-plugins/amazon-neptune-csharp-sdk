using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.DbParameterGroupApi;

/// <summary>
/// The inputs of the ResetDbParameterGroup operation.
/// </summary>
public sealed record ResetDbParameterGroupRequest
{
    public required ActionResetDbParameterGroupRequest Body { get; init; }
}
