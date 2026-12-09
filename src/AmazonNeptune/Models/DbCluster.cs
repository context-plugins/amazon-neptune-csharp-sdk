using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record DbCluster
{
    /// <summary>
    /// AllocatedStorage always returns 1, because Neptune DB cluster storage size is not fixed, but instead automatically adjusts as needed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocatedStorage")]
    public int? AllocatedStorage { get; init; }

    /// <summary>
    /// Provides the list of EC2 Availability Zones that instances in the DB cluster can be created in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZones")]
    public IReadOnlyList<string>? AvailabilityZones { get; init; }

    /// <summary>
    /// Specifies the number of days for which automatic DB snapshots are retained.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BackupRetentionPeriod")]
    public int? BackupRetentionPeriod { get; init; }

    /// <summary>
    /// Not supported by Neptune.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CharacterSetName")]
    public string? CharacterSetName { get; init; }

    /// <summary>
    /// Contains the name of the initial database of this DB cluster that was provided at create time, if one was specified when the DB cluster was created. This same name is returned for the life of the DB cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseName")]
    public string? DatabaseName { get; init; }

    /// <summary>
    /// Contains a user-supplied DB cluster identifier. This identifier is the unique key that identifies a DB cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterIdentifier")]
    public string? DbClusterIdentifier { get; init; }

    /// <summary>
    /// Specifies the name of the DB cluster parameter group for the DB cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterParameterGroup")]
    public string? DbClusterParameterGroup { get; init; }

    /// <summary>
    /// Specifies information on the subnet group associated with the DB cluster, including the name, description, and subnets in the subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBSubnetGroup")]
    public string? DbSubnetGroup { get; init; }

    /// <summary>
    /// Specifies the current state of this DB cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// Specifies the progress of the operation as a percentage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PercentProgress")]
    public string? PercentProgress { get; init; }

    /// <summary>
    /// Specifies the earliest time to which a database can be restored with point-in-time restore.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EarliestRestorableTime")]
    public DateTimeOffset? EarliestRestorableTime { get; init; }

    /// <summary>
    /// Specifies the connection endpoint for the primary instance of the DB cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Endpoint")]
    public string? Endpoint { get; init; }

    /// <summary>
    /// The reader endpoint for the DB cluster. The reader endpoint for a DB cluster load-balances connections across the Read Replicas that are available in a DB cluster. As clients request new connections to the reader endpoint, Neptune distributes the connection requests among the Read Replicas in the DB cluster. This functionality can help balance your read workload across multiple Read Replicas in your DB cluster. If a failover occurs, and the Read Replica that you are connected to is promoted to be the primary instance, your connection is dropped. To continue sending your read workload to other
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReaderEndpoint")]
    public string? ReaderEndpoint { get; init; }

    /// <summary>
    /// Specifies whether the DB cluster has instances in multiple Availability Zones.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiAZ")]
    public bool? MultiAz { get; init; }

    /// <summary>
    /// Provides the name of the database engine to be used for this DB cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// Indicates the database engine version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// Specifies the latest time to which a database can be restored with point-in-time restore.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestRestorableTime")]
    public DateTimeOffset? LatestRestorableTime { get; init; }

    /// <summary>
    /// Specifies the port that the database engine is listening on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// Not supported by Neptune.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterUsername")]
    public string? MasterUsername { get; init; }

    /// <summary>
    /// Not supported by Neptune.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterOptionGroupMemberships")]
    public IReadOnlyList<DbClusterOptionGroupStatus>? DbClusterOptionGroupMemberships { get; init; }

    /// <summary>
    /// Specifies the daily time range during which automated backups are created if automated backups are enabled, as determined by the BackupRetentionPeriod.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredBackupWindow")]
    public string? PreferredBackupWindow { get; init; }

    /// <summary>
    /// Specifies the weekly time range during which system maintenance can occur, in Universal Coordinated Time (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredMaintenanceWindow")]
    public string? PreferredMaintenanceWindow { get; init; }

    /// <summary>
    /// Not supported by Neptune.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationSourceIdentifier")]
    public string? ReplicationSourceIdentifier { get; init; }

    /// <summary>
    /// Contains one or more identifiers of the Read Replicas associated with this DB cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadReplicaIdentifiers")]
    public IReadOnlyList<string>? ReadReplicaIdentifiers { get; init; }

    /// <summary>
    /// Provides the list of instances that make up the DB cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterMembers")]
    public IReadOnlyList<DbClusterMember>? DbClusterMembers { get; init; }

    /// <summary>
    /// Provides a list of VPC security groups that the DB cluster belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcSecurityGroups")]
    public IReadOnlyList<VpcSecurityGroupMembership>? VpcSecurityGroups { get; init; }

    /// <summary>
    /// Specifies the ID that Amazon Route 53 assigns when you create a hosted zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostedZoneId")]
    public string? HostedZoneId { get; init; }

    /// <summary>
    /// Specifies whether the DB cluster is encrypted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageEncrypted")]
    public bool? StorageEncrypted { get; init; }

    /// <summary>
    /// If StorageEncrypted is true, the Amazon KMS key identifier for the encrypted DB cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// The Amazon Region-unique, immutable identifier for the DB cluster. This identifier is found in Amazon CloudTrail log entries whenever the Amazon KMS key for the DB cluster is accessed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DbClusterResourceId")]
    public string? DbClusterResourceId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the DB cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterArn")]
    public string? DbClusterArn { get; init; }

    /// <summary>
    /// Provides a list of the Amazon Identity and Access Management (IAM) roles that are associated with the DB cluster. IAM roles that are associated with a DB cluster grant permission for the DB cluster to access other Amazon services on your behalf.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedRoles")]
    public IReadOnlyList<DbClusterRole>? AssociatedRoles { get; init; }

    /// <summary>
    /// True if mapping of Amazon Identity and Access Management (IAM) accounts to database accounts is enabled, and otherwise false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IAMDatabaseAuthenticationEnabled")]
    public bool? IamDatabaseAuthenticationEnabled { get; init; }

    /// <summary>
    /// Identifies the clone group to which the DB cluster is associated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloneGroupId")]
    public string? CloneGroupId { get; init; }

    /// <summary>
    /// Specifies the time when the DB cluster was created, in Universal Coordinated Time (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterCreateTime")]
    public DateTimeOffset? ClusterCreateTime { get; init; }

    /// <summary>
    /// If set to true, tags are copied to any snapshot of the DB cluster that is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CopyTagsToSnapshot")]
    public bool? CopyTagsToSnapshot { get; init; }

    /// <summary>
    /// A list of the log types that this DB cluster is configured to export to CloudWatch Logs. Valid log types are: audit (to publish audit logs to CloudWatch) and slowquery (to publish slow-query logs to CloudWatch). See Publishing Neptune logs to Amazon CloudWatch logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnabledCloudwatchLogsExports")]
    public IReadOnlyList<string>? EnabledCloudwatchLogsExports { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PendingModifiedValues")]
    public ClusterPendingModifiedValues? PendingModifiedValues { get; init; }

    /// <summary>
    /// Indicates whether or not the DB cluster has deletion protection enabled. The database can't be deleted when deletion protection is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionProtection")]
    public bool? DeletionProtection { get; init; }

    /// <summary>
    /// If set to true, the DB cluster can be cloned across accounts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrossAccountClone")]
    public bool? CrossAccountClone { get; init; }

    /// <summary>
    /// Time at which the DB cluster will be automatically restarted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutomaticRestartTime")]
    public DateTimeOffset? AutomaticRestartTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerlessV2ScalingConfiguration")]
    public ServerlessV2ScalingConfigurationInfo? ServerlessV2ScalingConfiguration { get; init; }

    /// <summary>
    /// Contains a user-supplied global database cluster identifier. This identifier is the unique key that identifies a global database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalClusterIdentifier")]
    public string? GlobalClusterIdentifier { get; init; }

    /// <summary>
    /// The next time you can modify the DB cluster to use the iopt1 storage type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IOOptimizedNextAllowedModificationTime")]
    public DateTimeOffset? IoOptimizedNextAllowedModificationTime { get; init; }

    /// <summary>
    /// The storage type used by the DB cluster. Valid Values: standard – ( the default ) Provides cost-effective database storage for applications with moderate to small I/O usage. iopt1 – Enables I/O-Optimized storage that's designed to meet the needs of I/O-intensive graph workloads that require predictable pricing with low I/O latency and consistent I/O throughput. Neptune I/O-Optimized storage is only available starting with engine release 1.3.0.0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageType")]
    public string? StorageType { get; init; }

    /// <summary>
    /// The network type of the DB cluster. Valid Values: IPV4 – The DB cluster uses only IPv4 addresses for communication. DUAL – The DB cluster uses both IPv4 and IPv6 addresses for communication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkType")]
    public string? NetworkType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DbCluster? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllocatedStorage.ValueEquals(other.AllocatedStorage)
            && AvailabilityZones.ValueEquals(other.AvailabilityZones)
            && BackupRetentionPeriod.ValueEquals(other.BackupRetentionPeriod)
            && CharacterSetName.ValueEquals(other.CharacterSetName)
            && DatabaseName.ValueEquals(other.DatabaseName)
            && DbClusterIdentifier.ValueEquals(other.DbClusterIdentifier)
            && DbClusterParameterGroup.ValueEquals(other.DbClusterParameterGroup)
            && DbSubnetGroup.ValueEquals(other.DbSubnetGroup)
            && Status.ValueEquals(other.Status)
            && PercentProgress.ValueEquals(other.PercentProgress)
            && EarliestRestorableTime.ValueEquals(other.EarliestRestorableTime)
            && Endpoint.ValueEquals(other.Endpoint)
            && ReaderEndpoint.ValueEquals(other.ReaderEndpoint)
            && MultiAz.ValueEquals(other.MultiAz)
            && Engine.ValueEquals(other.Engine)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && LatestRestorableTime.ValueEquals(other.LatestRestorableTime)
            && Port.ValueEquals(other.Port)
            && MasterUsername.ValueEquals(other.MasterUsername)
            && DbClusterOptionGroupMemberships.ValueEquals(other.DbClusterOptionGroupMemberships)
            && PreferredBackupWindow.ValueEquals(other.PreferredBackupWindow)
            && PreferredMaintenanceWindow.ValueEquals(other.PreferredMaintenanceWindow)
            && ReplicationSourceIdentifier.ValueEquals(other.ReplicationSourceIdentifier)
            && ReadReplicaIdentifiers.ValueEquals(other.ReadReplicaIdentifiers)
            && DbClusterMembers.ValueEquals(other.DbClusterMembers)
            && VpcSecurityGroups.ValueEquals(other.VpcSecurityGroups)
            && HostedZoneId.ValueEquals(other.HostedZoneId)
            && StorageEncrypted.ValueEquals(other.StorageEncrypted)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && DbClusterResourceId.ValueEquals(other.DbClusterResourceId)
            && DbClusterArn.ValueEquals(other.DbClusterArn)
            && AssociatedRoles.ValueEquals(other.AssociatedRoles)
            && IamDatabaseAuthenticationEnabled.ValueEquals(other.IamDatabaseAuthenticationEnabled)
            && CloneGroupId.ValueEquals(other.CloneGroupId)
            && ClusterCreateTime.ValueEquals(other.ClusterCreateTime)
            && CopyTagsToSnapshot.ValueEquals(other.CopyTagsToSnapshot)
            && EnabledCloudwatchLogsExports.ValueEquals(other.EnabledCloudwatchLogsExports)
            && PendingModifiedValues.ValueEquals(other.PendingModifiedValues)
            && DeletionProtection.ValueEquals(other.DeletionProtection)
            && CrossAccountClone.ValueEquals(other.CrossAccountClone)
            && AutomaticRestartTime.ValueEquals(other.AutomaticRestartTime)
            && ServerlessV2ScalingConfiguration.ValueEquals(other.ServerlessV2ScalingConfiguration)
            && GlobalClusterIdentifier.ValueEquals(other.GlobalClusterIdentifier)
            && IoOptimizedNextAllowedModificationTime.ValueEquals(other.IoOptimizedNextAllowedModificationTime)
            && StorageType.ValueEquals(other.StorageType)
            && NetworkType.ValueEquals(other.NetworkType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllocatedStorage);
        hash.AddValue(AvailabilityZones);
        hash.AddValue(BackupRetentionPeriod);
        hash.AddValue(CharacterSetName);
        hash.AddValue(DatabaseName);
        hash.AddValue(DbClusterIdentifier);
        hash.AddValue(DbClusterParameterGroup);
        hash.AddValue(DbSubnetGroup);
        hash.AddValue(Status);
        hash.AddValue(PercentProgress);
        hash.AddValue(EarliestRestorableTime);
        hash.AddValue(Endpoint);
        hash.AddValue(ReaderEndpoint);
        hash.AddValue(MultiAz);
        hash.AddValue(Engine);
        hash.AddValue(EngineVersion);
        hash.AddValue(LatestRestorableTime);
        hash.AddValue(Port);
        hash.AddValue(MasterUsername);
        hash.AddValue(DbClusterOptionGroupMemberships);
        hash.AddValue(PreferredBackupWindow);
        hash.AddValue(PreferredMaintenanceWindow);
        hash.AddValue(ReplicationSourceIdentifier);
        hash.AddValue(ReadReplicaIdentifiers);
        hash.AddValue(DbClusterMembers);
        hash.AddValue(VpcSecurityGroups);
        hash.AddValue(HostedZoneId);
        hash.AddValue(StorageEncrypted);
        hash.AddValue(KmsKeyId);
        hash.AddValue(DbClusterResourceId);
        hash.AddValue(DbClusterArn);
        hash.AddValue(AssociatedRoles);
        hash.AddValue(IamDatabaseAuthenticationEnabled);
        hash.AddValue(CloneGroupId);
        hash.AddValue(ClusterCreateTime);
        hash.AddValue(CopyTagsToSnapshot);
        hash.AddValue(EnabledCloudwatchLogsExports);
        hash.AddValue(PendingModifiedValues);
        hash.AddValue(DeletionProtection);
        hash.AddValue(CrossAccountClone);
        hash.AddValue(AutomaticRestartTime);
        hash.AddValue(ServerlessV2ScalingConfiguration);
        hash.AddValue(GlobalClusterIdentifier);
        hash.AddValue(IoOptimizedNextAllowedModificationTime);
        hash.AddValue(StorageType);
        hash.AddValue(NetworkType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
