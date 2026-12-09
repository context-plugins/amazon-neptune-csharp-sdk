using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the ExecuteFastReset operation.
/// </summary>
public sealed record ExecuteFastResetRequest
{
    public SystemRequest? Body { get; init; }
}
