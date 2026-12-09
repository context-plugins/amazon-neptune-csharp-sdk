namespace AmazonNeptune.Requests.OpenCypher;

/// <summary>
/// The inputs of the GetOpenCypherQueryStatus operation.
/// </summary>
public sealed record GetOpenCypherQueryStatusRequest
{
    /// <summary>
    /// The unique ID of the openCypher query for which to retrieve the query status.
    /// </summary>
    public required string QueryId { get; init; }
}
