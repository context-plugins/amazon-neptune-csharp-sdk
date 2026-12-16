using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record ActionCreateDbClusterEndpointRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "CreateDBClusterEndpoint";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2014-10-31";

    /// <summary>
    /// The DB cluster identifier of the DB cluster associated with the endpoint. This parameter is stored as a lowercase string.
    /// </summary>
    [JsonPropertyName("DBClusterIdentifier")]
    public required string DbClusterIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier to use for the new endpoint. This parameter is stored as a lowercase string.
    /// </summary>
    [JsonPropertyName("DBClusterEndpointIdentifier")]
    public required string DbClusterEndpointIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the endpoint. One of: READER, WRITER, ANY.
    /// </summary>
    [JsonPropertyName("EndpointType")]
    public required string EndpointType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The tags to be assigned to the Amazon Neptune resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateDbClusterEndpointRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DbClusterIdentifier.ValueEquals(other.DbClusterIdentifier)
            && DbClusterEndpointIdentifier.ValueEquals(other.DbClusterEndpointIdentifier)
            && EndpointType.ValueEquals(other.EndpointType)
            && StaticMembers.ValueEquals(other.StaticMembers)
            && ExcludedMembers.ValueEquals(other.ExcludedMembers)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DbClusterIdentifier);
        hash.AddValue(DbClusterEndpointIdentifier);
        hash.AddValue(EndpointType);
        hash.AddValue(StaticMembers);
        hash.AddValue(ExcludedMembers);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
