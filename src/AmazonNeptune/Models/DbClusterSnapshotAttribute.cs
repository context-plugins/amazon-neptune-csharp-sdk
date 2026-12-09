using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record DbClusterSnapshotAttribute
{
    /// <summary>
    /// The name of the manual DB cluster snapshot attribute. The attribute named restore refers to the list of Amazon accounts that have permission to copy or restore the manual DB cluster snapshot. For more information, see the ModifyDBClusterSnapshotAttribute API action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeName")]
    public string? AttributeName { get; init; }

    /// <summary>
    /// The value(s) for the manual DB cluster snapshot attribute. If the AttributeName field is set to restore, then this element returns a list of IDs of the Amazon accounts that are authorized to copy or restore the manual DB cluster snapshot. If a value of all is in the list, then the manual DB cluster snapshot is public and available for any Amazon account to copy or restore.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeValues")]
    public IReadOnlyList<string>? AttributeValues { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DbClusterSnapshotAttribute? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AttributeName.ValueEquals(other.AttributeName)
            && AttributeValues.ValueEquals(other.AttributeValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AttributeName);
        hash.AddValue(AttributeValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
