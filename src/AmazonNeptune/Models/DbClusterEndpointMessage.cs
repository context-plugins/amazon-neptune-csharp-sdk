using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record DbClusterEndpointMessage
{
    /// <summary>
    /// An optional pagination token provided by a previous DescribeDBClusterEndpoints request. If this parameter is specified, the response includes only records beyond the marker, up to the value specified by MaxRecords.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    /// <summary>
    /// Contains the details of the endpoints associated with the cluster and matching any filter conditions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterEndpoints")]
    public IReadOnlyList<DbClusterEndpoint>? DbClusterEndpoints { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DbClusterEndpointMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Marker.ValueEquals(other.Marker)
            && DbClusterEndpoints.ValueEquals(other.DbClusterEndpoints)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Marker);
        hash.AddValue(DbClusterEndpoints);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
