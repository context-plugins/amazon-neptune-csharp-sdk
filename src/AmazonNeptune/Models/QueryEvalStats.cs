using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record QueryEvalStats
{
    /// <summary>
    /// Indicates how long the query waited, in milliseconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("waited")]
    public int? Waited { get; init; }

    /// <summary>
    /// The number of milliseconds the query has been running so far.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("elapsed")]
    public int? Elapsed { get; init; }

    /// <summary>
    /// Set to TRUE if the query was cancelled, or FALSE otherwise.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cancelled")]
    public bool? Cancelled { get; init; }

    /// <summary>
    /// The number of subqueries in this query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subqueries")]
    public IReadOnlyDictionary<string, JsonElement>? Subqueries
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(QueryEvalStats? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Waited.ValueEquals(other.Waited)
            && Elapsed.ValueEquals(other.Elapsed)
            && Cancelled.ValueEquals(other.Cancelled)
            && Subqueries.ValueEquals(other.Subqueries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Waited);
        hash.AddValue(Elapsed);
        hash.AddValue(Cancelled);
        hash.AddValue(Subqueries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
