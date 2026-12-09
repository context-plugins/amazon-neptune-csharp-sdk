using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record DbParameterGroupStatus
{
    /// <summary>
    /// The name of the DB parameter group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBParameterGroupName")]
    public string? DbParameterGroupName { get; init; }

    /// <summary>
    /// The status of parameter updates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParameterApplyStatus")]
    public string? ParameterApplyStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
