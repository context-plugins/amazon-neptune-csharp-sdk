namespace AmazonNeptune.Requests.Storage;

/// <summary>
/// The inputs of the GetIndexRebuildStatus operation.
/// </summary>
public sealed record GetIndexRebuildStatusRequest
{
    /// <summary>
    /// The unique identifier of the index rebuild job returned by the StartIndexRebuild operation.
    /// </summary>
    public required string RebuildId { get; init; }
}
