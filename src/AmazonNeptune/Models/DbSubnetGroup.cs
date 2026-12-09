using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record DbSubnetGroup
{
    /// <summary>
    /// The name of the DB subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBSubnetGroupName")]
    public string? DbSubnetGroupName { get; init; }

    /// <summary>
    /// Provides the description of the DB subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBSubnetGroupDescription")]
    public string? DbSubnetGroupDescription { get; init; }

    /// <summary>
    /// Provides the VpcId of the DB subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// Provides the status of the DB subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetGroupStatus")]
    public string? SubnetGroupStatus { get; init; }

    /// <summary>
    /// Contains a list of Subnet elements.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subnets")]
    public IReadOnlyList<Subnet>? Subnets { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the DB subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBSubnetGroupArn")]
    public string? DbSubnetGroupArn { get; init; }

    /// <summary>
    /// The network types supported by the DB subnet group. Valid network types include IPV4 and DUAL. A DB subnet group supports DUAL if all subnets in the group have both IPv4 and IPv6 CIDRs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedNetworkTypes")]
    public IReadOnlyList<string>? SupportedNetworkTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DbSubnetGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DbSubnetGroupName.ValueEquals(other.DbSubnetGroupName)
            && DbSubnetGroupDescription.ValueEquals(other.DbSubnetGroupDescription)
            && VpcId.ValueEquals(other.VpcId)
            && SubnetGroupStatus.ValueEquals(other.SubnetGroupStatus)
            && Subnets.ValueEquals(other.Subnets)
            && DbSubnetGroupArn.ValueEquals(other.DbSubnetGroupArn)
            && SupportedNetworkTypes.ValueEquals(other.SupportedNetworkTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DbSubnetGroupName);
        hash.AddValue(DbSubnetGroupDescription);
        hash.AddValue(VpcId);
        hash.AddValue(SubnetGroupStatus);
        hash.AddValue(Subnets);
        hash.AddValue(DbSubnetGroupArn);
        hash.AddValue(SupportedNetworkTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
