namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the StartGraph operation.
/// </summary>
public sealed record StartGraphRequest
{
    /// <summary>
    /// The unique identifier of the Neptune Analytics graph.
    /// </summary>
    public required string GraphIdentifier { get; init; }
}
