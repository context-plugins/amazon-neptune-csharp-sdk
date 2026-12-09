using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record StorageMetrics
{
    /// <summary>
    /// Storage size in bytes.
    /// </summary>
    [JsonPropertyName("sizeInBytes")]
    public required int SizeInBytes { get; init; }

    /// <summary>
    /// The number of entries.
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
