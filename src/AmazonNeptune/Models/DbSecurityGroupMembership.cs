using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record DbSecurityGroupMembership
{
    /// <summary>
    /// The name of the DB security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBSecurityGroupName")]
    public string? DbSecurityGroupName { get; init; }

    /// <summary>
    /// The status of the DB security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
