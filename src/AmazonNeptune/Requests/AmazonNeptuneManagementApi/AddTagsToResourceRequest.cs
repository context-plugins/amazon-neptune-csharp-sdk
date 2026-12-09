using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.AmazonNeptuneManagementApi;

/// <summary>
/// The inputs of the AddTagsToResource operation.
/// </summary>
public sealed record AddTagsToResourceRequest
{
    public required ActionAddTagsToResourceRequest Body { get; init; }
}
