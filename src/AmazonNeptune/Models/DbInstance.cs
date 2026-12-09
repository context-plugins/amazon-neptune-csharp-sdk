using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record DbInstance
{
    /// <summary>
    /// Contains a user-supplied database identifier. This identifier is the unique key that identifies a DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBInstanceIdentifier")]
    public string? DbInstanceIdentifier { get; init; }

    /// <summary>
    /// Contains the name of the compute and memory capacity class of the DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBInstanceClass")]
    public string? DbInstanceClass { get; init; }

    /// <summary>
    /// Provides the name of the database engine to be used for this DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// Specifies the current state of this database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBInstanceStatus")]
    public string? DbInstanceStatus { get; init; }

    /// <summary>
    /// Not supported by Neptune.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterUsername")]
    public string? MasterUsername { get; init; }

    /// <summary>
    /// The database name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBName")]
    public string? DbName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Endpoint")]
    public Endpoint? Endpoint { get; init; }

    /// <summary>
    /// Not supported by Neptune.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocatedStorage")]
    public int? AllocatedStorage { get; init; }

    /// <summary>
    /// Provides the date and time the DB instance was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceCreateTime")]
    public DateTimeOffset? InstanceCreateTime { get; init; }

    /// <summary>
    /// Specifies the daily time range during which automated backups are created if automated backups are enabled, as determined by the BackupRetentionPeriod.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredBackupWindow")]
    public string? PreferredBackupWindow { get; init; }

    /// <summary>
    /// Specifies the number of days for which automatic DB snapshots are retained.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BackupRetentionPeriod")]
    public int? BackupRetentionPeriod { get; init; }

    /// <summary>
    /// Provides List of DB security group elements containing only DBSecurityGroup.Name and DBSecurityGroup.Status subelements.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBSecurityGroups")]
    public IReadOnlyList<DbSecurityGroupMembership>? DbSecurityGroups { get; init; }

    /// <summary>
    /// Provides a list of VPC security group elements that the DB instance belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcSecurityGroups")]
    public IReadOnlyList<VpcSecurityGroupMembership>? VpcSecurityGroups { get; init; }

    /// <summary>
    /// Provides the list of DB parameter groups applied to this DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBParameterGroups")]
    public IReadOnlyList<DbParameterGroupStatus>? DbParameterGroups { get; init; }

    /// <summary>
    /// Specifies the name of the Availability Zone the DB instance is located in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBSubnetGroup")]
    public DbSubnetGroup? DbSubnetGroup { get; init; }

    /// <summary>
    /// Specifies the weekly time range during which system maintenance can occur, in Universal Coordinated Time (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredMaintenanceWindow")]
    public string? PreferredMaintenanceWindow { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PendingModifiedValues")]
    public PendingModifiedValues? PendingModifiedValues { get; init; }

    /// <summary>
    /// Specifies the latest time to which a database can be restored with point-in-time restore.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestRestorableTime")]
    public DateTimeOffset? LatestRestorableTime { get; init; }

    /// <summary>
    /// Specifies if the DB instance is a Multi-AZ deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiAZ")]
    public bool? MultiAz { get; init; }

    /// <summary>
    /// Indicates the database engine version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// Indicates that minor version patches are applied automatically.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoMinorVersionUpgrade")]
    public bool? AutoMinorVersionUpgrade { get; init; }

    /// <summary>
    /// Contains the identifier of the source DB instance if this DB instance is a Read Replica.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadReplicaSourceDBInstanceIdentifier")]
    public string? ReadReplicaSourceDbInstanceIdentifier { get; init; }

    /// <summary>
    /// Contains one or more identifiers of the Read Replicas associated with this DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadReplicaDBInstanceIdentifiers")]
    public IReadOnlyList<string>? ReadReplicaDbInstanceIdentifiers { get; init; }

    /// <summary>
    /// Contains one or more identifiers of DB clusters that are Read Replicas of this DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadReplicaDBClusterIdentifiers")]
    public IReadOnlyList<string>? ReadReplicaDbClusterIdentifiers { get; init; }

    /// <summary>
    /// License model information for this DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LicenseModel")]
    public string? LicenseModel { get; init; }

    /// <summary>
    /// Specifies the Provisioned IOPS (I/O operations per second) value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Iops")]
    public int? Iops { get; init; }

    /// <summary>
    /// (Not supported by Neptune)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OptionGroupMemberships")]
    public IReadOnlyList<OptionGroupMembership>? OptionGroupMemberships { get; init; }

    /// <summary>
    /// (Not supported by Neptune)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CharacterSetName")]
    public string? CharacterSetName { get; init; }

    /// <summary>
    /// If present, specifies the name of the secondary Availability Zone for a DB instance with multi-AZ support.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryAvailabilityZone")]
    public string? SecondaryAvailabilityZone { get; init; }

    /// <summary>
    /// Indicates whether the DB instance is publicly accessible. When the DB instance is publicly accessible and you connect from outside of the DB instance's virtual private cloud (VPC), its Domain Name System (DNS) endpoint resolves to the public IP address. When you connect from within the same VPC as the DB instance, the endpoint resolves to the private IP address. Access to the DB instance is ultimately controlled by the security group it uses. That public access isn't permitted if the security group assigned to the DB cluster doesn't permit it. When the DB instance isn't publicly accessible, it
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PubliclyAccessible")]
    public bool? PubliclyAccessible { get; init; }

    /// <summary>
    /// The status of a Read Replica. If the instance is not a Read Replica, this is blank.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusInfos")]
    public IReadOnlyList<DbInstanceStatusInfo>? StatusInfos { get; init; }

    /// <summary>
    /// Specifies the storage type associated with the DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageType")]
    public string? StorageType { get; init; }

    /// <summary>
    /// The ARN from the key store with which the instance is associated for TDE encryption.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TdeCredentialArn")]
    public string? TdeCredentialArn { get; init; }

    /// <summary>
    /// Specifies the port that the DB instance listens on. If the DB instance is part of a DB cluster, this can be a different port than the DB cluster port.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DbInstancePort")]
    public int? DbInstancePort { get; init; }

    /// <summary>
    /// If the DB instance is a member of a DB cluster, contains the name of the DB cluster that the DB instance is a member of.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterIdentifier")]
    public string? DbClusterIdentifier { get; init; }

    /// <summary>
    /// Not supported: The encryption for DB instances is managed by the DB cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageEncrypted")]
    public bool? StorageEncrypted { get; init; }

    /// <summary>
    /// Not supported: The encryption for DB instances is managed by the DB cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// The Amazon Region-unique, immutable identifier for the DB instance. This identifier is found in Amazon CloudTrail log entries whenever the Amazon KMS key for the DB instance is accessed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DbiResourceId")]
    public string? DbiResourceId { get; init; }

    /// <summary>
    /// The identifier of the CA certificate for this DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CACertificateIdentifier")]
    public string? CaCertificateIdentifier { get; init; }

    /// <summary>
    /// Not supported
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainMemberships")]
    public IReadOnlyList<DomainMembership>? DomainMemberships { get; init; }

    /// <summary>
    /// Specifies whether tags are copied from the DB instance to snapshots of the DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CopyTagsToSnapshot")]
    public bool? CopyTagsToSnapshot { get; init; }

    /// <summary>
    /// The interval, in seconds, between points when Enhanced Monitoring metrics are collected for the DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MonitoringInterval")]
    public int? MonitoringInterval { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon CloudWatch Logs log stream that receives the Enhanced Monitoring metrics data for the DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnhancedMonitoringResourceArn")]
    public string? EnhancedMonitoringResourceArn { get; init; }

    /// <summary>
    /// The ARN for the IAM role that permits Neptune to send Enhanced Monitoring metrics to Amazon CloudWatch Logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MonitoringRoleArn")]
    public string? MonitoringRoleArn { get; init; }

    /// <summary>
    /// A value that specifies the order in which a Read Replica is promoted to the primary instance after a failure of the existing primary instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PromotionTier")]
    public int? PromotionTier { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBInstanceArn")]
    public string? DbInstanceArn { get; init; }

    /// <summary>
    /// Not supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timezone")]
    public string? Timezone { get; init; }

    /// <summary>
    /// True if Amazon Identity and Access Management (IAM) authentication is enabled, and otherwise false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IAMDatabaseAuthenticationEnabled")]
    public bool? IamDatabaseAuthenticationEnabled { get; init; }

    /// <summary>
    /// (Not supported by Neptune)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerformanceInsightsEnabled")]
    public bool? PerformanceInsightsEnabled { get; init; }

    /// <summary>
    /// (Not supported by Neptune)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerformanceInsightsKMSKeyId")]
    public string? PerformanceInsightsKmsKeyId { get; init; }

    /// <summary>
    /// A list of log types that this DB instance is configured to export to CloudWatch Logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnabledCloudwatchLogsExports")]
    public IReadOnlyList<string>? EnabledCloudwatchLogsExports { get; init; }

    /// <summary>
    /// Indicates whether or not the DB instance has deletion protection enabled. The instance can't be deleted when deletion protection is enabled. See Deleting a DB Instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionProtection")]
    public bool? DeletionProtection { get; init; }

    /// <summary>
    /// The network type of the DB instance. Inherited from the DB cluster. Valid Values: IPV4, DUAL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkType")]
    public string? NetworkType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DbInstance? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DbInstanceIdentifier.ValueEquals(other.DbInstanceIdentifier)
            && DbInstanceClass.ValueEquals(other.DbInstanceClass)
            && Engine.ValueEquals(other.Engine)
            && DbInstanceStatus.ValueEquals(other.DbInstanceStatus)
            && MasterUsername.ValueEquals(other.MasterUsername)
            && DbName.ValueEquals(other.DbName)
            && Endpoint.ValueEquals(other.Endpoint)
            && AllocatedStorage.ValueEquals(other.AllocatedStorage)
            && InstanceCreateTime.ValueEquals(other.InstanceCreateTime)
            && PreferredBackupWindow.ValueEquals(other.PreferredBackupWindow)
            && BackupRetentionPeriod.ValueEquals(other.BackupRetentionPeriod)
            && DbSecurityGroups.ValueEquals(other.DbSecurityGroups)
            && VpcSecurityGroups.ValueEquals(other.VpcSecurityGroups)
            && DbParameterGroups.ValueEquals(other.DbParameterGroups)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && DbSubnetGroup.ValueEquals(other.DbSubnetGroup)
            && PreferredMaintenanceWindow.ValueEquals(other.PreferredMaintenanceWindow)
            && PendingModifiedValues.ValueEquals(other.PendingModifiedValues)
            && LatestRestorableTime.ValueEquals(other.LatestRestorableTime)
            && MultiAz.ValueEquals(other.MultiAz)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && AutoMinorVersionUpgrade.ValueEquals(other.AutoMinorVersionUpgrade)
            && ReadReplicaSourceDbInstanceIdentifier.ValueEquals(other.ReadReplicaSourceDbInstanceIdentifier)
            && ReadReplicaDbInstanceIdentifiers.ValueEquals(other.ReadReplicaDbInstanceIdentifiers)
            && ReadReplicaDbClusterIdentifiers.ValueEquals(other.ReadReplicaDbClusterIdentifiers)
            && LicenseModel.ValueEquals(other.LicenseModel)
            && Iops.ValueEquals(other.Iops)
            && OptionGroupMemberships.ValueEquals(other.OptionGroupMemberships)
            && CharacterSetName.ValueEquals(other.CharacterSetName)
            && SecondaryAvailabilityZone.ValueEquals(other.SecondaryAvailabilityZone)
            && PubliclyAccessible.ValueEquals(other.PubliclyAccessible)
            && StatusInfos.ValueEquals(other.StatusInfos)
            && StorageType.ValueEquals(other.StorageType)
            && TdeCredentialArn.ValueEquals(other.TdeCredentialArn)
            && DbInstancePort.ValueEquals(other.DbInstancePort)
            && DbClusterIdentifier.ValueEquals(other.DbClusterIdentifier)
            && StorageEncrypted.ValueEquals(other.StorageEncrypted)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && DbiResourceId.ValueEquals(other.DbiResourceId)
            && CaCertificateIdentifier.ValueEquals(other.CaCertificateIdentifier)
            && DomainMemberships.ValueEquals(other.DomainMemberships)
            && CopyTagsToSnapshot.ValueEquals(other.CopyTagsToSnapshot)
            && MonitoringInterval.ValueEquals(other.MonitoringInterval)
            && EnhancedMonitoringResourceArn.ValueEquals(other.EnhancedMonitoringResourceArn)
            && MonitoringRoleArn.ValueEquals(other.MonitoringRoleArn)
            && PromotionTier.ValueEquals(other.PromotionTier)
            && DbInstanceArn.ValueEquals(other.DbInstanceArn)
            && Timezone.ValueEquals(other.Timezone)
            && IamDatabaseAuthenticationEnabled.ValueEquals(other.IamDatabaseAuthenticationEnabled)
            && PerformanceInsightsEnabled.ValueEquals(other.PerformanceInsightsEnabled)
            && PerformanceInsightsKmsKeyId.ValueEquals(other.PerformanceInsightsKmsKeyId)
            && EnabledCloudwatchLogsExports.ValueEquals(other.EnabledCloudwatchLogsExports)
            && DeletionProtection.ValueEquals(other.DeletionProtection)
            && NetworkType.ValueEquals(other.NetworkType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DbInstanceIdentifier);
        hash.AddValue(DbInstanceClass);
        hash.AddValue(Engine);
        hash.AddValue(DbInstanceStatus);
        hash.AddValue(MasterUsername);
        hash.AddValue(DbName);
        hash.AddValue(Endpoint);
        hash.AddValue(AllocatedStorage);
        hash.AddValue(InstanceCreateTime);
        hash.AddValue(PreferredBackupWindow);
        hash.AddValue(BackupRetentionPeriod);
        hash.AddValue(DbSecurityGroups);
        hash.AddValue(VpcSecurityGroups);
        hash.AddValue(DbParameterGroups);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(DbSubnetGroup);
        hash.AddValue(PreferredMaintenanceWindow);
        hash.AddValue(PendingModifiedValues);
        hash.AddValue(LatestRestorableTime);
        hash.AddValue(MultiAz);
        hash.AddValue(EngineVersion);
        hash.AddValue(AutoMinorVersionUpgrade);
        hash.AddValue(ReadReplicaSourceDbInstanceIdentifier);
        hash.AddValue(ReadReplicaDbInstanceIdentifiers);
        hash.AddValue(ReadReplicaDbClusterIdentifiers);
        hash.AddValue(LicenseModel);
        hash.AddValue(Iops);
        hash.AddValue(OptionGroupMemberships);
        hash.AddValue(CharacterSetName);
        hash.AddValue(SecondaryAvailabilityZone);
        hash.AddValue(PubliclyAccessible);
        hash.AddValue(StatusInfos);
        hash.AddValue(StorageType);
        hash.AddValue(TdeCredentialArn);
        hash.AddValue(DbInstancePort);
        hash.AddValue(DbClusterIdentifier);
        hash.AddValue(StorageEncrypted);
        hash.AddValue(KmsKeyId);
        hash.AddValue(DbiResourceId);
        hash.AddValue(CaCertificateIdentifier);
        hash.AddValue(DomainMemberships);
        hash.AddValue(CopyTagsToSnapshot);
        hash.AddValue(MonitoringInterval);
        hash.AddValue(EnhancedMonitoringResourceArn);
        hash.AddValue(MonitoringRoleArn);
        hash.AddValue(PromotionTier);
        hash.AddValue(DbInstanceArn);
        hash.AddValue(Timezone);
        hash.AddValue(IamDatabaseAuthenticationEnabled);
        hash.AddValue(PerformanceInsightsEnabled);
        hash.AddValue(PerformanceInsightsKmsKeyId);
        hash.AddValue(EnabledCloudwatchLogsExports);
        hash.AddValue(DeletionProtection);
        hash.AddValue(NetworkType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
