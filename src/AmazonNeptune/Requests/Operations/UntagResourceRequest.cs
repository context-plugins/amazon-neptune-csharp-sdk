using System.Collections.Generic;

namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// ARN of the resource whose tag needs to be removed.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// Tag keys for the tags to be removed.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
