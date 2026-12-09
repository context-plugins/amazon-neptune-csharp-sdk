using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the CopyDbClusterSnapshot operation.
/// </summary>
public sealed record CopyDbClusterSnapshotRequest
{
    public required ActionCopyDbClusterSnapshotRequest Body { get; init; }
}
