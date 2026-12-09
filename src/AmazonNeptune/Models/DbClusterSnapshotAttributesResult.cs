using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record DbClusterSnapshotAttributesResult
{
    /// <summary>
    /// The identifier of the manual DB cluster snapshot that the attributes apply to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterSnapshotIdentifier")]
    public string? DbClusterSnapshotIdentifier { get; init; }

    /// <summary>
    /// The list of attributes and values for the manual DB cluster snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterSnapshotAttributes")]
    public IReadOnlyList<DbClusterSnapshotAttribute>? DbClusterSnapshotAttributes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DbClusterSnapshotAttributesResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DbClusterSnapshotIdentifier.ValueEquals(other.DbClusterSnapshotIdentifier)
            && DbClusterSnapshotAttributes.ValueEquals(other.DbClusterSnapshotAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DbClusterSnapshotIdentifier);
        hash.AddValue(DbClusterSnapshotAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
