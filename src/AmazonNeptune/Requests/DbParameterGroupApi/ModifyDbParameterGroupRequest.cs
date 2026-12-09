using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.DbParameterGroupApi;

/// <summary>
/// The inputs of the ModifyDbParameterGroup operation.
/// </summary>
public sealed record ModifyDbParameterGroupRequest
{
    public required ActionModifyDbParameterGroupRequest Body { get; init; }
}
