using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record ActionRebootDbInstanceRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "RebootDBInstance";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2014-10-31";

    /// <summary>
    /// The DB instance identifier. This parameter is stored as a lowercase string. Constraints: Must match the identifier of an existing DBInstance.
    /// </summary>
    [JsonPropertyName("DBInstanceIdentifier")]
    public required string DbInstanceIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When true, the reboot is conducted through a MultiAZ failover. Constraint: You can't specify true if the instance is not configured for MultiAZ.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ForceFailover")]
    public bool? ForceFailover { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
