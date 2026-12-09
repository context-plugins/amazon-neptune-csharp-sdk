using AmazonNeptune.Models.Enums;

namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the GetPropertygraphSummary operation.
/// </summary>
public sealed record GetPropertygraphSummaryRequest
{
    /// <summary>
    /// Mode can take one of two values: BASIC (the default), and DETAILED.
    /// </summary>
    public ModeVariantVcfqqe? Mode { get; init; }
}
