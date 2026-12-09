using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record ListOpenCypherQueriesOutput
{
    /// <summary>
    /// The number of queries that have been accepted but not yet completed, including queries in the queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acceptedQueryCount")]
    public int? AcceptedQueryCount { get; init; }

    /// <summary>
    /// The number of currently running openCypher queries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runningQueryCount")]
    public int? RunningQueryCount { get; init; }

    /// <summary>
    /// A list of current openCypher queries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queries")]
    public IReadOnlyList<GremlinQueryStatus>? Queries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListOpenCypherQueriesOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AcceptedQueryCount.ValueEquals(other.AcceptedQueryCount)
            && RunningQueryCount.ValueEquals(other.RunningQueryCount)
            && Queries.ValueEquals(other.Queries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AcceptedQueryCount);
        hash.AddValue(RunningQueryCount);
        hash.AddValue(Queries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
