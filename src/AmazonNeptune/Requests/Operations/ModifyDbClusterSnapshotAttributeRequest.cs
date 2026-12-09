using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.Operations;

/// <summary>
/// The inputs of the ModifyDbClusterSnapshotAttribute operation.
/// </summary>
public sealed record ModifyDbClusterSnapshotAttributeRequest
{
    public required ActionModifyDbClusterSnapshotAttributeRequest Body { get; init; }
}
