using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record DbInstanceStatusInfo
{
    /// <summary>
    /// This value is currently "read replication."
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusType")]
    public string? StatusType { get; init; }

    /// <summary>
    /// Boolean value that is true if the instance is operating normally, or false if the instance is in an error state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Normal")]
    public bool? Normal { get; init; }

    /// <summary>
    /// Status of the DB instance. For a StatusType of read replica, the values can be replicating, error, stopped, or terminated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// Details of the error if there is an error for the instance. If the instance is not in an error state, this value is blank.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
