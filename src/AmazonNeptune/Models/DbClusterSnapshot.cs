using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record DbClusterSnapshot
{
    /// <summary>
    /// Provides the list of EC2 Availability Zones that instances in the DB cluster snapshot can be restored in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZones")]
    public IReadOnlyList<string>? AvailabilityZones { get; init; }

    /// <summary>
    /// Specifies the identifier for a DB cluster snapshot. Must match the identifier of an existing snapshot. After you restore a DB cluster using a DBClusterSnapshotIdentifier, you must specify the same DBClusterSnapshotIdentifier for any future updates to the DB cluster. When you specify this property for an update, the DB cluster is not restored from the snapshot again, and the data in the database is not changed. However, if you don't specify the DBClusterSnapshotIdentifier, an empty DB cluster is created, and the original DB cluster is deleted. If you specify a property that is different from th
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterSnapshotIdentifier")]
    public string? DbClusterSnapshotIdentifier { get; init; }

    /// <summary>
    /// Specifies the DB cluster identifier of the DB cluster that this DB cluster snapshot was created from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterIdentifier")]
    public string? DbClusterIdentifier { get; init; }

    /// <summary>
    /// Provides the time when the snapshot was taken, in Universal Coordinated Time (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotCreateTime")]
    public DateTimeOffset? SnapshotCreateTime { get; init; }

    /// <summary>
    /// Specifies the name of the database engine.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// Specifies the allocated storage size in gibibytes (GiB).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocatedStorage")]
    public int? AllocatedStorage { get; init; }

    /// <summary>
    /// Specifies the status of this DB cluster snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// Specifies the port that the DB cluster was listening on at the time of the snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// Provides the VPC ID associated with the DB cluster snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// Specifies the time when the DB cluster was created, in Universal Coordinated Time (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterCreateTime")]
    public DateTimeOffset? ClusterCreateTime { get; init; }

    /// <summary>
    /// Not supported by Neptune.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterUsername")]
    public string? MasterUsername { get; init; }

    /// <summary>
    /// Provides the version of the database engine for this DB cluster snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// Provides the license model information for this DB cluster snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LicenseModel")]
    public string? LicenseModel { get; init; }

    /// <summary>
    /// Provides the type of the DB cluster snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotType")]
    public string? SnapshotType { get; init; }

    /// <summary>
    /// Specifies the percentage of the estimated data that has been transferred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PercentProgress")]
    public int? PercentProgress { get; init; }

    /// <summary>
    /// Specifies whether the DB cluster snapshot is encrypted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageEncrypted")]
    public bool? StorageEncrypted { get; init; }

    /// <summary>
    /// If StorageEncrypted is true, the Amazon KMS key identifier for the encrypted DB cluster snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the DB cluster snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterSnapshotArn")]
    public string? DbClusterSnapshotArn { get; init; }

    /// <summary>
    /// If the DB cluster snapshot was copied from a source DB cluster snapshot, the Amazon Resource Name (ARN) for the source DB cluster snapshot, otherwise, a null value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceDBClusterSnapshotArn")]
    public string? SourceDbClusterSnapshotArn { get; init; }

    /// <summary>
    /// True if mapping of Amazon Identity and Access Management (IAM) accounts to database accounts is enabled, and otherwise false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IAMDatabaseAuthenticationEnabled")]
    public bool? IamDatabaseAuthenticationEnabled { get; init; }

    /// <summary>
    /// The storage type associated with the DB cluster snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageType")]
    public string? StorageType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DbClusterSnapshot? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AvailabilityZones.ValueEquals(other.AvailabilityZones)
            && DbClusterSnapshotIdentifier.ValueEquals(other.DbClusterSnapshotIdentifier)
            && DbClusterIdentifier.ValueEquals(other.DbClusterIdentifier)
            && SnapshotCreateTime.ValueEquals(other.SnapshotCreateTime)
            && Engine.ValueEquals(other.Engine)
            && AllocatedStorage.ValueEquals(other.AllocatedStorage)
            && Status.ValueEquals(other.Status)
            && Port.ValueEquals(other.Port)
            && VpcId.ValueEquals(other.VpcId)
            && ClusterCreateTime.ValueEquals(other.ClusterCreateTime)
            && MasterUsername.ValueEquals(other.MasterUsername)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && LicenseModel.ValueEquals(other.LicenseModel)
            && SnapshotType.ValueEquals(other.SnapshotType)
            && PercentProgress.ValueEquals(other.PercentProgress)
            && StorageEncrypted.ValueEquals(other.StorageEncrypted)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && DbClusterSnapshotArn.ValueEquals(other.DbClusterSnapshotArn)
            && SourceDbClusterSnapshotArn.ValueEquals(other.SourceDbClusterSnapshotArn)
            && IamDatabaseAuthenticationEnabled.ValueEquals(other.IamDatabaseAuthenticationEnabled)
            && StorageType.ValueEquals(other.StorageType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AvailabilityZones);
        hash.AddValue(DbClusterSnapshotIdentifier);
        hash.AddValue(DbClusterIdentifier);
        hash.AddValue(SnapshotCreateTime);
        hash.AddValue(Engine);
        hash.AddValue(AllocatedStorage);
        hash.AddValue(Status);
        hash.AddValue(Port);
        hash.AddValue(VpcId);
        hash.AddValue(ClusterCreateTime);
        hash.AddValue(MasterUsername);
        hash.AddValue(EngineVersion);
        hash.AddValue(LicenseModel);
        hash.AddValue(SnapshotType);
        hash.AddValue(PercentProgress);
        hash.AddValue(StorageEncrypted);
        hash.AddValue(KmsKeyId);
        hash.AddValue(DbClusterSnapshotArn);
        hash.AddValue(SourceDbClusterSnapshotArn);
        hash.AddValue(IamDatabaseAuthenticationEnabled);
        hash.AddValue(StorageType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
