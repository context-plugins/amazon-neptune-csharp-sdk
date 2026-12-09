namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the CancelIndexRebuild operation.
/// </summary>
public sealed record CancelIndexRebuildRequest
{
    /// <summary>
    /// The unique identifier of the index rebuild job to cancel.
    /// </summary>
    public required string RebuildId { get; init; }
}
