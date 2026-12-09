using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the RemoveTagsFromResource operation.
/// </summary>
public sealed record RemoveTagsFromResourceRequest
{
    public required ActionRemoveTagsFromResourceRequest Body { get; init; }
}
