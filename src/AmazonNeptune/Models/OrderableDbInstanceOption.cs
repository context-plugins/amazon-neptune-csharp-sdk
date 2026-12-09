using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record OrderableDbInstanceOption
{
    /// <summary>
    /// The engine type of a DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The engine version of a DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The DB instance class for a DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBInstanceClass")]
    public string? DbInstanceClass { get; init; }

    /// <summary>
    /// The license model for a DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LicenseModel")]
    public string? LicenseModel { get; init; }

    /// <summary>
    /// A list of Availability Zones for a DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZones")]
    public IReadOnlyList<AvailabilityZone>? AvailabilityZones { get; init; }

    /// <summary>
    /// Indicates whether a DB instance is Multi-AZ capable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiAZCapable")]
    public bool? MultiAzCapable { get; init; }

    /// <summary>
    /// Indicates whether a DB instance can have a Read Replica.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadReplicaCapable")]
    public bool? ReadReplicaCapable { get; init; }

    /// <summary>
    /// Indicates whether a DB instance is in a VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Vpc")]
    public bool? Vpc { get; init; }

    /// <summary>
    /// Indicates whether a DB instance supports encrypted storage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportsStorageEncryption")]
    public bool? SupportsStorageEncryption { get; init; }

    /// <summary>
    /// Not applicable. In Neptune the storage type is managed at the DB Cluster level.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageType")]
    public string? StorageType { get; init; }

    /// <summary>
    /// Indicates whether a DB instance supports provisioned IOPS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportsIops")]
    public bool? SupportsIops { get; init; }

    /// <summary>
    /// Indicates whether a DB instance supports Enhanced Monitoring at intervals from 1 to 60 seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportsEnhancedMonitoring")]
    public bool? SupportsEnhancedMonitoring { get; init; }

    /// <summary>
    /// Indicates whether a DB instance supports IAM database authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportsIAMDatabaseAuthentication")]
    public bool? SupportsIamDatabaseAuthentication { get; init; }

    /// <summary>
    /// (Not supported by Neptune)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportsPerformanceInsights")]
    public bool? SupportsPerformanceInsights { get; init; }

    /// <summary>
    /// Minimum storage size for a DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinStorageSize")]
    public int? MinStorageSize { get; init; }

    /// <summary>
    /// Maximum storage size for a DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxStorageSize")]
    public int? MaxStorageSize { get; init; }

    /// <summary>
    /// Minimum total provisioned IOPS for a DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinIopsPerDbInstance")]
    public int? MinIopsPerDbInstance { get; init; }

    /// <summary>
    /// Maximum total provisioned IOPS for a DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxIopsPerDbInstance")]
    public int? MaxIopsPerDbInstance { get; init; }

    /// <summary>
    /// Minimum provisioned IOPS per GiB for a DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinIopsPerGib")]
    public double? MinIopsPerGib { get; init; }

    /// <summary>
    /// Maximum provisioned IOPS per GiB for a DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxIopsPerGib")]
    public double? MaxIopsPerGib { get; init; }

    /// <summary>
    /// A value that indicates whether you can use Neptune global databases with a specific combination of other DB engine attributes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportsGlobalDatabases")]
    public bool? SupportsGlobalDatabases { get; init; }

    /// <summary>
    /// The network types supported by the orderable DB instance option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedNetworkTypes")]
    public IReadOnlyList<string>? SupportedNetworkTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OrderableDbInstanceOption? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Engine.ValueEquals(other.Engine)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && DbInstanceClass.ValueEquals(other.DbInstanceClass)
            && LicenseModel.ValueEquals(other.LicenseModel)
            && AvailabilityZones.ValueEquals(other.AvailabilityZones)
            && MultiAzCapable.ValueEquals(other.MultiAzCapable)
            && ReadReplicaCapable.ValueEquals(other.ReadReplicaCapable)
            && Vpc.ValueEquals(other.Vpc)
            && SupportsStorageEncryption.ValueEquals(other.SupportsStorageEncryption)
            && StorageType.ValueEquals(other.StorageType)
            && SupportsIops.ValueEquals(other.SupportsIops)
            && SupportsEnhancedMonitoring.ValueEquals(other.SupportsEnhancedMonitoring)
            && SupportsIamDatabaseAuthentication.ValueEquals(other.SupportsIamDatabaseAuthentication)
            && SupportsPerformanceInsights.ValueEquals(other.SupportsPerformanceInsights)
            && MinStorageSize.ValueEquals(other.MinStorageSize)
            && MaxStorageSize.ValueEquals(other.MaxStorageSize)
            && MinIopsPerDbInstance.ValueEquals(other.MinIopsPerDbInstance)
            && MaxIopsPerDbInstance.ValueEquals(other.MaxIopsPerDbInstance)
            && MinIopsPerGib.ValueEquals(other.MinIopsPerGib)
            && MaxIopsPerGib.ValueEquals(other.MaxIopsPerGib)
            && SupportsGlobalDatabases.ValueEquals(other.SupportsGlobalDatabases)
            && SupportedNetworkTypes.ValueEquals(other.SupportedNetworkTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Engine);
        hash.AddValue(EngineVersion);
        hash.AddValue(DbInstanceClass);
        hash.AddValue(LicenseModel);
        hash.AddValue(AvailabilityZones);
        hash.AddValue(MultiAzCapable);
        hash.AddValue(ReadReplicaCapable);
        hash.AddValue(Vpc);
        hash.AddValue(SupportsStorageEncryption);
        hash.AddValue(StorageType);
        hash.AddValue(SupportsIops);
        hash.AddValue(SupportsEnhancedMonitoring);
        hash.AddValue(SupportsIamDatabaseAuthentication);
        hash.AddValue(SupportsPerformanceInsights);
        hash.AddValue(MinStorageSize);
        hash.AddValue(MaxStorageSize);
        hash.AddValue(MinIopsPerDbInstance);
        hash.AddValue(MaxIopsPerDbInstance);
        hash.AddValue(MinIopsPerGib);
        hash.AddValue(MaxIopsPerGib);
        hash.AddValue(SupportsGlobalDatabases);
        hash.AddValue(SupportedNetworkTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
