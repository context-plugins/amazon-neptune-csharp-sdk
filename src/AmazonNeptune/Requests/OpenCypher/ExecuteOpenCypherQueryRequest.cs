using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.OpenCypher;

/// <summary>
/// The inputs of the ExecuteOpenCypherQuery operation.
/// </summary>
public sealed record ExecuteOpenCypherQueryRequest
{
    public OpencypherRequest? Body { get; init; }
}
