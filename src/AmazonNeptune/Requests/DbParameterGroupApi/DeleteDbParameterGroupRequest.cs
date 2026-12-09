using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.DbParameterGroupApi;

/// <summary>
/// The inputs of the DeleteDbParameterGroup operation.
/// </summary>
public sealed record DeleteDbParameterGroupRequest
{
    public required ActionDeleteDbParameterGroupRequest Body { get; init; }
}
