using AmazonNeptune.Models.Enums;

namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the GetRdfGraphSummary operation.
/// </summary>
public sealed record GetRdfGraphSummaryRequest
{
    /// <summary>
    /// Mode can take one of two values: BASIC (the default), and DETAILED.
    /// </summary>
    public ModeVariantVcfqqe? Mode { get; init; }
}
