namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the StopGraph operation.
/// </summary>
public sealed record StopGraphRequest
{
    /// <summary>
    /// The unique identifier of the Neptune Analytics graph.
    /// </summary>
    public required string GraphIdentifier { get; init; }
}
