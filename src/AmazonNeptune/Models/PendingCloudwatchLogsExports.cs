using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record PendingCloudwatchLogsExports
{
    /// <summary>
    /// Log types that are in the process of being deactivated. After they are deactivated, these log types aren't exported to CloudWatch Logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogTypesToEnable")]
    public IReadOnlyList<string>? LogTypesToEnable { get; init; }

    /// <summary>
    /// Log types that are in the process of being enabled. After they are enabled, these log types are exported to CloudWatch Logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogTypesToDisable")]
    public IReadOnlyList<string>? LogTypesToDisable { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PendingCloudwatchLogsExports? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LogTypesToEnable.ValueEquals(other.LogTypesToEnable)
            && LogTypesToDisable.ValueEquals(other.LogTypesToDisable)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LogTypesToEnable);
        hash.AddValue(LogTypesToDisable);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
