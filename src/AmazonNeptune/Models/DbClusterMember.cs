using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record DbClusterMember
{
    /// <summary>
    /// Specifies the instance identifier for this member of the DB cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBInstanceIdentifier")]
    public string? DbInstanceIdentifier { get; init; }

    /// <summary>
    /// Value that is true if the cluster member is the primary instance for the DB cluster and false otherwise.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsClusterWriter")]
    public bool? IsClusterWriter { get; init; }

    /// <summary>
    /// Specifies the status of the DB cluster parameter group for this member of the DB cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterParameterGroupStatus")]
    public string? DbClusterParameterGroupStatus { get; init; }

    /// <summary>
    /// A value that specifies the order in which a Read Replica is promoted to the primary instance after a failure of the existing primary instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PromotionTier")]
    public int? PromotionTier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
