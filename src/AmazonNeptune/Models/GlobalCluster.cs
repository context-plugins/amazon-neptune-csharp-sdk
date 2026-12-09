using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record GlobalCluster
{
    /// <summary>
    /// Contains a user-supplied global database cluster identifier. This identifier is the unique key that identifies a global database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalClusterIdentifier")]
    public string? GlobalClusterIdentifier { get; init; }

    /// <summary>
    /// An immutable identifier for the global database that is unique within all regions. This identifier is found in CloudTrail log entries whenever the KMS key for the DB cluster is accessed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalClusterResourceId")]
    public string? GlobalClusterResourceId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the global database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalClusterArn")]
    public string? GlobalClusterArn { get; init; }

    /// <summary>
    /// Specifies the current state of this global database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The Neptune database engine used by the global database ("neptune").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The Neptune engine version used by the global database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The default database name within the new global database cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseName")]
    public string? DatabaseName { get; init; }

    /// <summary>
    /// The storage encryption setting for the global database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageEncrypted")]
    public bool? StorageEncrypted { get; init; }

    /// <summary>
    /// The deletion protection setting for the global database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionProtection")]
    public bool? DeletionProtection { get; init; }

    /// <summary>
    /// A list of cluster ARNs and instance ARNs for all the DB clusters that are part of the global database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalClusterMembers")]
    public IReadOnlyList<GlobalClusterMember>? GlobalClusterMembers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailoverState")]
    public FailoverState? FailoverState { get; init; }

    /// <summary>
    /// A list of global cluster tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagList")]
    public IReadOnlyList<Tag>? TagList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GlobalCluster? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GlobalClusterIdentifier.ValueEquals(other.GlobalClusterIdentifier)
            && GlobalClusterResourceId.ValueEquals(other.GlobalClusterResourceId)
            && GlobalClusterArn.ValueEquals(other.GlobalClusterArn)
            && Status.ValueEquals(other.Status)
            && Engine.ValueEquals(other.Engine)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && DatabaseName.ValueEquals(other.DatabaseName)
            && StorageEncrypted.ValueEquals(other.StorageEncrypted)
            && DeletionProtection.ValueEquals(other.DeletionProtection)
            && GlobalClusterMembers.ValueEquals(other.GlobalClusterMembers)
            && FailoverState.ValueEquals(other.FailoverState)
            && TagList.ValueEquals(other.TagList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GlobalClusterIdentifier);
        hash.AddValue(GlobalClusterResourceId);
        hash.AddValue(GlobalClusterArn);
        hash.AddValue(Status);
        hash.AddValue(Engine);
        hash.AddValue(EngineVersion);
        hash.AddValue(DatabaseName);
        hash.AddValue(StorageEncrypted);
        hash.AddValue(DeletionProtection);
        hash.AddValue(GlobalClusterMembers);
        hash.AddValue(FailoverState);
        hash.AddValue(TagList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
