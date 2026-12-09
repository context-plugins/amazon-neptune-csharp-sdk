using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record RebootDbInstanceResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBInstance")]
    public DbInstance? DbInstance { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
