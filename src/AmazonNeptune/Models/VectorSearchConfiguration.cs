using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record VectorSearchConfiguration
{
    /// <summary>
    /// The number of dimensions.
    /// </summary>
    [JsonPropertyName("dimension")]
    public required int Dimension { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
