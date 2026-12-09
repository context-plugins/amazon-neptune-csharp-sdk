using AmazonNeptune.Models.Enums;

namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the GetGraphSummary operation.
/// </summary>
public sealed record GetGraphSummaryRequest
{
    /// <summary>
    /// The summary mode can take one of two values: basic (the default), and detailed.
    /// </summary>
    public Mode? Mode { get; init; }

    /// <summary>
    /// The unique identifier of the Neptune Analytics graph.
    /// </summary>
    public required string GraphIdentifier { get; init; }
}
