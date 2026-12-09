using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record NeptuneDbNodeStructure
{
    /// <summary>
    /// Number of nodes that have this specific structure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("count")]
    public int? Count { get; init; }

    /// <summary>
    /// A list of the node properties present in this specific structure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodeProperties")]
    public IReadOnlyList<string>? NodeProperties { get; init; }

    /// <summary>
    /// A list of distinct outgoing edge labels present in this specific structure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("distinctOutgoingEdgeLabels")]
    public IReadOnlyList<string>? DistinctOutgoingEdgeLabels { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NeptuneDbNodeStructure? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Count.ValueEquals(other.Count)
            && NodeProperties.ValueEquals(other.NodeProperties)
            && DistinctOutgoingEdgeLabels.ValueEquals(other.DistinctOutgoingEdgeLabels)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Count);
        hash.AddValue(NodeProperties);
        hash.AddValue(DistinctOutgoingEdgeLabels);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
