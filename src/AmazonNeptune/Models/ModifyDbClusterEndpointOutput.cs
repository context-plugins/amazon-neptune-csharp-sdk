using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record ModifyDbClusterEndpointOutput
{
    /// <summary>
    /// The identifier associated with the endpoint. This parameter is stored as a lowercase string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterEndpointIdentifier")]
    public string? DbClusterEndpointIdentifier { get; init; }

    /// <summary>
    /// The DB cluster identifier of the DB cluster associated with the endpoint. This parameter is stored as a lowercase string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterIdentifier")]
    public string? DbClusterIdentifier { get; init; }

    /// <summary>
    /// A unique system-generated identifier for an endpoint. It remains the same for the whole life of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterEndpointResourceIdentifier")]
    public string? DbClusterEndpointResourceIdentifier { get; init; }

    /// <summary>
    /// The DNS address of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Endpoint")]
    public string? Endpoint { get; init; }

    /// <summary>
    /// The current status of the endpoint. One of: creating, available, deleting, inactive, modifying. The inactive state applies to an endpoint that cannot be used for a certain kind of cluster, such as a writer endpoint for a read-only secondary cluster in a global database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The type of the endpoint. One of: READER, WRITER, CUSTOM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointType")]
    public string? EndpointType { get; init; }

    /// <summary>
    /// The type associated with a custom endpoint. One of: READER, WRITER, ANY.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomEndpointType")]
    public string? CustomEndpointType { get; init; }

    /// <summary>
    /// List of DB instance identifiers that are part of the custom endpoint group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaticMembers")]
    public IReadOnlyList<string>? StaticMembers { get; init; }

    /// <summary>
    /// List of DB instance identifiers that aren't part of the custom endpoint group. All other eligible instances are reachable through the custom endpoint. Only relevant if the list of static members is empty.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludedMembers")]
    public IReadOnlyList<string>? ExcludedMembers { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterEndpointArn")]
    public string? DbClusterEndpointArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModifyDbClusterEndpointOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DbClusterEndpointIdentifier.ValueEquals(other.DbClusterEndpointIdentifier)
            && DbClusterIdentifier.ValueEquals(other.DbClusterIdentifier)
            && DbClusterEndpointResourceIdentifier.ValueEquals(other.DbClusterEndpointResourceIdentifier)
            && Endpoint.ValueEquals(other.Endpoint)
            && Status.ValueEquals(other.Status)
            && EndpointType.ValueEquals(other.EndpointType)
            && CustomEndpointType.ValueEquals(other.CustomEndpointType)
            && StaticMembers.ValueEquals(other.StaticMembers)
            && ExcludedMembers.ValueEquals(other.ExcludedMembers)
            && DbClusterEndpointArn.ValueEquals(other.DbClusterEndpointArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DbClusterEndpointIdentifier);
        hash.AddValue(DbClusterIdentifier);
        hash.AddValue(DbClusterEndpointResourceIdentifier);
        hash.AddValue(Endpoint);
        hash.AddValue(Status);
        hash.AddValue(EndpointType);
        hash.AddValue(CustomEndpointType);
        hash.AddValue(StaticMembers);
        hash.AddValue(ExcludedMembers);
        hash.AddValue(DbClusterEndpointArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
