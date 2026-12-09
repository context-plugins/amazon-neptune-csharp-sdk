namespace AmazonNeptune.Requests.OpenCypher;

/// <summary>
/// The inputs of the CancelOpenCypherQuery operation.
/// </summary>
public sealed record CancelOpenCypherQueryRequest
{
    /// <summary>
    /// The unique ID of the openCypher query to cancel.
    /// </summary>
    public required string QueryId { get; init; }

    /// <summary>
    /// If set to TRUE, causes the cancelation of the openCypher query to happen silently.
    /// </summary>
    public bool? Silent { get; init; }
}
