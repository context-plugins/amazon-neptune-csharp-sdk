using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.OpenCypher;

/// <summary>
/// The inputs of the ExecuteOpenCypherExplainQuery operation.
/// </summary>
public sealed record ExecuteOpenCypherExplainQueryRequest
{
    public OpencypherExplainRequest? Body { get; init; }
}
