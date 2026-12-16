using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record ActionModifyDbClusterEndpointRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "ModifyDBClusterEndpoint";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2014-10-31";

    /// <summary>
    /// The identifier of the endpoint to modify. This parameter is stored as a lowercase string.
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
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointType")]
    public string? EndpointType { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyDbClusterEndpointRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DbClusterEndpointIdentifier.ValueEquals(other.DbClusterEndpointIdentifier)
            && EndpointType.ValueEquals(other.EndpointType)
            && StaticMembers.ValueEquals(other.StaticMembers)
            && ExcludedMembers.ValueEquals(other.ExcludedMembers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DbClusterEndpointIdentifier);
        hash.AddValue(EndpointType);
        hash.AddValue(StaticMembers);
        hash.AddValue(ExcludedMembers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
