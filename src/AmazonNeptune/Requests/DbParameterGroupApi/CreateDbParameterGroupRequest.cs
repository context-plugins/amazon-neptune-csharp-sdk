using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.DbParameterGroupApi;

/// <summary>
/// The inputs of the CreateDbParameterGroup operation.
/// </summary>
public sealed record CreateDbParameterGroupRequest
{
    public required ActionCreateDbParameterGroupRequest Body { get; init; }
}
