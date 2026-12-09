using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.AmazonNeptuneManagementApi;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    public required ActionListTagsForResourceRequest Body { get; init; }
}
