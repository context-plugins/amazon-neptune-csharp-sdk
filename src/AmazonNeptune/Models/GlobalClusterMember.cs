using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record GlobalClusterMember
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for each Neptune cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterArn")]
    public string? DbClusterArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for each read-only secondary cluster associated with the Neptune global database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Readers")]
    public IReadOnlyList<string>? Readers { get; init; }

    /// <summary>
    /// Specifies whether the Neptune cluster is the primary cluster (that is, has read-write capability) for the Neptune global database with which it is associated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsWriter")]
    public bool? IsWriter { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GlobalClusterMember? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DbClusterArn.ValueEquals(other.DbClusterArn)
            && Readers.ValueEquals(other.Readers)
            && IsWriter.ValueEquals(other.IsWriter)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DbClusterArn);
        hash.AddValue(Readers);
        hash.AddValue(IsWriter);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
